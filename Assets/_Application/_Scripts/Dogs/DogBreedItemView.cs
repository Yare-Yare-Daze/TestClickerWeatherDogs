using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DogBreedItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text _label;
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _loader;

    private DogBreedListItem _item;
    private Action<DogBreedListItem> _onClicked;

    public string BreedId => _item.Id;

    private void Awake()
    {
        if (_button != null)
        {
            _button.onClick.AddListener(HandleClick);
        }

        SetDetailsLoading(false);
    }

    public void SetDetailsLoading(bool isActive)
    {
        if (_loader != null)
        {
            _loader.SetActive(isActive);
        }
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(HandleClick);
        }
    }

    public void Setup(int index, DogBreedListItem item, Action<DogBreedListItem> onClicked)
    {
        _item = item;
        _onClicked = onClicked;

        if (_label != null)
        {
            _label.text = $"{index + 1} - {item.Name}";
        }

        SetDetailsLoading(false);
    }

    private void HandleClick()
    {
        _onClicked?.Invoke(_item);
    }
}
