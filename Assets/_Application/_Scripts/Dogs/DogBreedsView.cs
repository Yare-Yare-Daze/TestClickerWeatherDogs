using System;
using System.Collections.Generic;
using UnityEngine;

public class DogBreedsView : MonoBehaviour
{
    [SerializeField] private Transform _contentRoot;
    [SerializeField] private DogBreedItemView _itemPrefab;
    [SerializeField] private GameObject _listLoader;

    private readonly List<DogBreedItemView> _activeItems = new();
    private readonly Stack<DogBreedItemView> _pooledItems = new();

    public void SetListLoading(bool isActive)
    {
        if (_listLoader != null)
        {
            _listLoader.SetActive(isActive);
        }
    }

    public void SetDetailsLoading(bool isActive)
    {
        for (var i = 0; i < _activeItems.Count; i++)
        {
            _activeItems[i].SetDetailsLoading(isActive);
        }
    }

    public void SetDetailsLoadingForBreed(string breedId, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(breedId))
        {
            return;
        }

        for (var i = 0; i < _activeItems.Count; i++)
        {
            var item = _activeItems[i];
            if (item.BreedId == breedId)
            {
                item.SetDetailsLoading(isActive);
                return;
            }
        }
    }

    public void ShowBreeds(DogBreedListItem[] breeds, Action<DogBreedListItem> onItemClicked)
    {
        RecycleItems();

        if (breeds == null || _itemPrefab == null || _contentRoot == null)
        {
            return;
        }

        for (var i = 0; i < breeds.Length; i++)
        {
            var view = GetItem();
            view.gameObject.SetActive(true);
            view.Setup(i, breeds[i], onItemClicked);
            _activeItems.Add(view);
        }
    }

    private DogBreedItemView GetItem()
    {
        if (_pooledItems.Count > 0)
        {
            return _pooledItems.Pop();
        }

        return Instantiate(_itemPrefab, _contentRoot);
    }

    private void RecycleItems()
    {
        for (var i = 0; i < _activeItems.Count; i++)
        {
            var item = _activeItems[i];
            item.SetDetailsLoading(false);
            item.gameObject.SetActive(false);
            _pooledItems.Push(item);
        }

        _activeItems.Clear();
    }
}
