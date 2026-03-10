using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class DogScreen : Screen
{
    private const string BreedsOwnerId = "dog_breeds";
    private const string BreedFactOwnerId = "dog_fact";

    [SerializeField] private DogBreedsView _breedsView;
    [SerializeField] private DogBreedPopupView _popupView;
    [SerializeField] private int _maxBreeds = 10;

    [Inject] private IRequestQueue _requestQueue;
    [Inject] private IDogService _dogService;

    private CancellationTokenSource _visibilityCts;

    public override void OnScreenShown()
    {
        CanvasGroup.alpha = 1f;
        CanvasGroup.interactable = true;
        CanvasGroup.blocksRaycasts = true;

        _visibilityCts = new CancellationTokenSource();
        _popupView?.Hide();
        _ = LoadBreedsAsync(_visibilityCts.Token);
    }

    public override void OnScreenHidden()
    {
        CanvasGroup.alpha = 0f;
        CanvasGroup.interactable = false;
        CanvasGroup.blocksRaycasts = false;

        _visibilityCts?.Cancel();
        _visibilityCts?.Dispose();
        _visibilityCts = null;

        _requestQueue.CancelOwner(BreedsOwnerId);
        _requestQueue.CancelOwner(BreedFactOwnerId);

        _breedsView?.SetListLoading(false);
        _breedsView?.SetDetailsLoading(false);
        _popupView?.Hide();
    }

    private async Task LoadBreedsAsync(CancellationToken token)
    {
        _breedsView?.SetListLoading(true);

        try
        {
            var breeds = await _requestQueue.Enqueue(BreedsOwnerId,
                requestToken => _dogService.GetBreedsAsync(_maxBreeds, requestToken));

            if (token.IsCancellationRequested)
            {
                return;
            }

            _breedsView?.ShowBreeds(breeds, OnBreedClicked);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to load dog breeds: {exception.Message}");
        }
        finally
        {
            _breedsView?.SetListLoading(false);
        }
    }

    private void OnBreedClicked(DogBreedListItem breed)
    {
        _requestQueue.CancelOwner(BreedFactOwnerId);
        _popupView?.Hide();

        if (_visibilityCts == null || _visibilityCts.IsCancellationRequested)
        {
            return;
        }

        _breedsView?.SetDetailsLoading(false);
        _breedsView?.SetDetailsLoadingForBreed(breed.Id, true);

        _ = LoadBreedFactAsync(breed, _visibilityCts.Token);
    }

    private async Task LoadBreedFactAsync(DogBreedListItem breed, CancellationToken token)
    {
        try
        {
            var fact = await _requestQueue.Enqueue(BreedFactOwnerId,
                requestToken => _dogService.GetBreedFactAsync(breed.Id, requestToken));

            if (token.IsCancellationRequested)
            {
                return;
            }

            _popupView?.Show(fact.Name, fact.Description);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to load breed facts: {exception.Message}");
        }
        finally
        {
            _breedsView?.SetDetailsLoadingForBreed(breed.Id, false);
        }
    }
}
