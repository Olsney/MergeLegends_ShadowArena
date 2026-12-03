using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.UI.DOTWeenAnimation
{
    public class ButtonHoverAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private float _hoverScale = 1.05f;
        [SerializeField] private float _hoverDuration = 0.2f;
        [SerializeField] private Ease _hoverEase = Ease.OutQuad;

        private Transform _transform;
        private Vector3 _originalScale;
        private Tween _hoverTween;

        public event Action<bool> OnHoverStateChanged;

        public bool IsHovering { get; private set; }


        private void Awake()
        {
            _transform = transform;
            _originalScale = _transform.localScale;
        }

        private void OnDestroy()
        {
            _hoverTween?.Kill();

            if (_transform != null)
                DOTween.Kill(_transform);

            DOTween.Kill(gameObject);
        }

        private void OnDisable()
        {
            _hoverTween?.Kill();

            if (_transform != null)
                _transform.localScale = _originalScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            IsHovering = true;
            OnHoverStateChanged?.Invoke(true);
            ApplyHoverScale();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            IsHovering = false;
            OnHoverStateChanged?.Invoke(false);
            _hoverTween?.Kill();
            _hoverTween = _transform.DOScale(_originalScale, _hoverDuration).SetEase(_hoverEase);
        }

        public void ApplyHoverScale()
        {
            _hoverTween?.Kill();
            _hoverTween = _transform.DOScale(_hoverScale, _hoverDuration).SetEase(_hoverEase);
        }

        public void ReturnToOriginalScale()
        {
            _hoverTween?.Kill();
            _hoverTween = _transform.DOScale(_originalScale, _hoverDuration).SetEase(_hoverEase);
        }
    }
}