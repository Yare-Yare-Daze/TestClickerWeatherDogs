using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine.Networking;

public static class UnityWebRequestExtensions
{
    public static async Task<string> GetTextAsync(string url, CancellationToken cancellationToken)
    {
        using (var request = UnityWebRequest.Get(url))
        {
            await request.SendWithCancellation(cancellationToken);

            if (request.result != UnityWebRequest.Result.Success)
            {
                throw new Exception($"Request failed ({request.responseCode}): {request.error}");
            }

            return request.downloadHandler.text;
        }
    }

    public static async Task SendWithCancellation(this UnityWebRequest request, CancellationToken cancellationToken)
    {
        var operation = request.SendWebRequest();
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        operation.completed += _ => completion.TrySetResult(true);

        CancellationTokenRegistration registration = default;
        if (cancellationToken.CanBeCanceled)
        {
            registration = cancellationToken.Register(() =>
            {
                request.Abort();
                completion.TrySetCanceled(cancellationToken);
            });
        }

        try
        {
            await completion.Task;
        }
        finally
        {
            registration.Dispose();
        }
    }
}
