using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TechnicalTest.Task1.Data;
using DG.Tweening;

namespace TechnicalTest.Task1.UI
{
    public class ClientDetailPopup : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject _popupPanel;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _pointsText;
        [SerializeField] private TextMeshProUGUI _addressText;
        [SerializeField] private Button _closeButton;
        [SerializeField] private CanvasGroup _backgroundDimmer;

        [Header("Animation Settings")]
        [SerializeField] private float _fadeInDuration = 0.3f;
        [SerializeField] private float _scaleInDuration = 0.4f;
        [SerializeField] private float _fadeOutDuration = 0.2f;
        [SerializeField] private float _scaleOutDuration = 0.3f;
        [SerializeField] private float _dimmerAlpha = 0.7f;

        private void Awake()
        {
            ValidateReferences();

            if (_closeButton != null)
                _closeButton.onClick.AddListener(Hide);

            if (_popupPanel != null)
                _popupPanel.SetActive(false);

            if (_backgroundDimmer != null)
            {
                _backgroundDimmer.alpha = 0f;
                _backgroundDimmer.blocksRaycasts = false;
            }
        }

        private void OnDestroy()
        {
            if (_closeButton != null)
                _closeButton.onClick.RemoveListener(Hide);
        }

        private void ValidateReferences()
        {
            if (_popupPanel == null)
                Debug.LogError("[ClientDetailPopup] Popup Panel is not assigned!");

            if (_nameText == null)
                Debug.LogError("[ClientDetailPopup] Name Text is not assigned!");

            if (_pointsText == null)
                Debug.LogError("[ClientDetailPopup] Points Text is not assigned!");

            if (_addressText == null)
                Debug.LogError("[ClientDetailPopup] Address Text is not assigned!");

            if (_closeButton == null)
                Debug.LogError("[ClientDetailPopup] Close Button is not assigned!");

            if (_backgroundDimmer == null)
                Debug.LogError("[ClientDetailPopup] Background Dimmer is not assigned!");
        }

        public void Show(ClientData client)
        {
            if (client == null)
            {
                Debug.LogError("[ClientDetailPopup] Cannot show popup - client data is null!");
                return;
            }

            Debug.Log($"[ClientDetailPopup] Showing details for: {client.name}");

            // Set text content
            if (_nameText != null)
                _nameText.text = client.name;

            if (_pointsText != null)
                _pointsText.text = $"Points: {client.points}";

            if (_addressText != null)
                _addressText.text = client.address;

            // Show panel
            if (_popupPanel != null)
                _popupPanel.SetActive(true);

            if (_backgroundDimmer != null)
                _backgroundDimmer.blocksRaycasts = true;

            // Animate in
            AnimateIn();
        }

        public void Hide()
        {
            Debug.Log("[ClientDetailPopup] Hiding popup");
            AnimateOut();
        }

        private void AnimateIn()
        {
            // Fade in dimmer
            if (_backgroundDimmer != null)
            {
                _backgroundDimmer.DOFade(_dimmerAlpha, _fadeInDuration);
            }

            // Scale in panel
            if (_popupPanel != null)
            {
                _popupPanel.transform.localScale = Vector3.zero;
                _popupPanel.transform.DOScale(1f, _scaleInDuration)
                    .SetEase(Ease.OutBack);
            }
        }

        private void AnimateOut()
        {
            // Fade out dimmer
            if (_backgroundDimmer != null)
            {
                _backgroundDimmer.DOFade(0f, _fadeOutDuration);
                _backgroundDimmer.blocksRaycasts = false;
            }

            // Scale out panel
            if (_popupPanel != null)
            {
                _popupPanel.transform.DOScale(0f, _scaleOutDuration)
                    .SetEase(Ease.InBack)
                    .OnComplete(() =>
                    {
                        if (_popupPanel != null)
                            _popupPanel.SetActive(false);
                    });
            }
        }
    }
}