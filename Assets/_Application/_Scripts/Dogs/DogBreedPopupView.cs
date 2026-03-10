using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DogBreedPopupView : MonoBehaviour
{
    [SerializeField] private RectTransform _popupRoot;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TMP_Text _title;
    [SerializeField] private TMP_Text _description;
    [SerializeField] private Button _closeButton;

    private Tween _activeTween;
    private Coroutine _layoutRefreshCoroutine;

    private void Awake()
    {
        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(Hide);
        }

        HideImmediate();
    }

    private void OnDestroy()
    {
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        _activeTween?.Kill();

        if (_layoutRefreshCoroutine != null)
        {
            StopCoroutine(_layoutRefreshCoroutine);
        }
    }

    public void Show(string breedName, string description)
    {
        gameObject.SetActive(true);

        if (_title != null)
        {
            _title.text = breedName;
        }

        if (_description != null)
        {
            _description.text = description;
            _description.ForceMeshUpdate();
        }

        RefreshLayoutNow();

        if (_layoutRefreshCoroutine != null)
        {
            StopCoroutine(_layoutRefreshCoroutine);
        }

        _layoutRefreshCoroutine = StartCoroutine(RefreshLayoutNextFrame());

        _activeTween?.Kill();

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
            _activeTween = _canvasGroup.DOFade(1f, 0.2f);
        }

        if (_popupRoot != null)
        {
            _popupRoot.localScale = Vector3.one * 0.95f;
            _popupRoot.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        }
    }

    public void Hide()
    {
        _activeTween?.Kill();

        if (_layoutRefreshCoroutine != null)
        {
            StopCoroutine(_layoutRefreshCoroutine);
            _layoutRefreshCoroutine = null;
        }

        if (_canvasGroup == null)
        {
            gameObject.SetActive(false);
            return;
        }

        _activeTween = _canvasGroup.DOFade(0f, 0.15f)
            .OnComplete(() => gameObject.SetActive(false));
    }

    private IEnumerator RefreshLayoutNextFrame()
    {
        yield return null;
        RefreshLayoutNow();
        _layoutRefreshCoroutine = null;
    }

    private void RefreshLayoutNow()
    {
        Canvas.ForceUpdateCanvases();

        if (_popupRoot != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_popupRoot);

            if (_popupRoot.parent is RectTransform parentRect)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
            }
        }
    }

    private void HideImmediate()
    {
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
        }

        gameObject.SetActive(false);
    }
}
