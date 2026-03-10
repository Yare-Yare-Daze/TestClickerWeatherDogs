using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ClickerButtonView : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private ParticleSystem _tapParticle;
    [SerializeField] private Image _floatingMoneyPrefab;
    [SerializeField] private Transform _floatingMoneyRoot;

    public event Action OnButtonClicked;
    
    [Inject] private AudioManager _audioManager;

    private void Awake()
    {
        if (_button != null)
        {
            _button.onClick.AddListener(OnClick);
        }
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClick);
        }
    }

    public void PlayCollectFeedback(int reward)
    {
        if (_button != null)
        {
            _button.transform.DOPunchScale(Vector3.one * 0.08f, 0.2f, 8, 0.7f);
        }

        if (_tapParticle != null)
        {
            _tapParticle.Play();
        }

        if (_audioManager != null)
        {
            _audioManager.PlayPitchedSound(AudioSourceType.CoinClick);
        }

        if (_floatingMoneyPrefab != null && _floatingMoneyRoot != null)
        {
            var instance = Instantiate(_floatingMoneyPrefab, _floatingMoneyRoot);

            var rectTransform = instance.rectTransform;
            rectTransform.anchoredPosition = Vector2.zero;
            instance.DOFade(0f, 0.55f).SetEase(Ease.OutQuad);
            rectTransform.DOAnchorPosY(80f, 0.55f).SetEase(Ease.OutQuad)
                .OnComplete(() => Destroy(instance.gameObject));
        }
    }

    private void OnClick()
    {
        OnButtonClicked?.Invoke();
    }
}

