using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class RequestQueueBehaviour : MonoBehaviour, IRequestQueue
{
    private readonly List<IQueuedRequest> _queue = new();
    private IQueuedRequest _currentRequest;
    private bool _isProcessing;

    public Task<T> Enqueue<T>(string ownerId, Func<CancellationToken, Task<T>> operation)
    {
        var request = new QueuedRequest<T>(ownerId, operation);
        _queue.Add(request);

        if (!_isProcessing)
        {
            _isProcessing = true;
            StartCoroutine(ProcessQueue());
        }

        return request.Result;
    }

    public void CancelOwner(string ownerId)
    {
        if (string.IsNullOrWhiteSpace(ownerId))
        {
            return;
        }

        for (var i = _queue.Count - 1; i >= 0; i--)
        {
            if (_queue[i].OwnerId != ownerId)
            {
                continue;
            }

            _queue[i].Cancel();
            _queue.RemoveAt(i);
        }

        if (_currentRequest != null && _currentRequest.OwnerId == ownerId)
        {
            _currentRequest.Cancel();
        }
    }

    private System.Collections.IEnumerator ProcessQueue()
    {
        while (_queue.Count > 0)
        {
            _currentRequest = _queue[0];
            _queue.RemoveAt(0);
            _currentRequest.Start();

            while (!_currentRequest.IsCompleted)
            {
                yield return null;
            }

            _currentRequest = null;
        }

        _isProcessing = false;
    }

    private void OnDestroy()
    {
        _currentRequest?.Cancel();

        for (var i = 0; i < _queue.Count; i++)
        {
            _queue[i].Cancel();
        }

        _queue.Clear();
    }

    private interface IQueuedRequest
    {
        string OwnerId { get; }
        bool IsCompleted { get; }

        void Start();
        void Cancel();
    }

    private class QueuedRequest<T> : IQueuedRequest
    {
        private readonly Func<CancellationToken, Task<T>> _operation;
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly TaskCompletionSource<T> _taskCompletion;

        public QueuedRequest(string ownerId, Func<CancellationToken, Task<T>> operation)
        {
            OwnerId = ownerId;
            _operation = operation;
            _cancellationTokenSource = new CancellationTokenSource();
            _taskCompletion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public string OwnerId { get; }

        public bool IsCompleted { get; private set; }

        public Task<T> Result => _taskCompletion.Task;

        public void Start()
        {
            _ = ExecuteAsync();
        }

        public void Cancel()
        {
            if (_cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            _cancellationTokenSource.Cancel();
            _taskCompletion.TrySetCanceled(_cancellationTokenSource.Token);
        }

        private async Task ExecuteAsync()
        {
            if (_cancellationTokenSource.IsCancellationRequested)
            {
                IsCompleted = true;
                return;
            }

            try
            {
                var result = await _operation(_cancellationTokenSource.Token);

                if (_cancellationTokenSource.IsCancellationRequested)
                {
                    _taskCompletion.TrySetCanceled(_cancellationTokenSource.Token);
                }
                else
                {
                    _taskCompletion.TrySetResult(result);
                }
            }
            catch (OperationCanceledException)
            {
                _taskCompletion.TrySetCanceled(_cancellationTokenSource.Token);
            }
            catch (Exception exception)
            {
                _taskCompletion.TrySetException(exception);
            }
            finally
            {
                IsCompleted = true;
            }
        }
    }
}
