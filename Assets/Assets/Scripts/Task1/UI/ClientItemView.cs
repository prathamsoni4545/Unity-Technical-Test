using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TechnicalTest.Task1.Data;
using DG.Tweening;

namespace TechnicalTest.Task1.UI
{
    public class ClientItemView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _labelText;
        [SerializeField] private TextMeshProUGUI _pointsText;
        [SerializeField] private Button _button;

        [Header("Animation Settings")]
        [SerializeField] private float _punchScale = 0.1f;
        [SerializeField] private float _punchDuration = 0.2f;

        private Action _onClick;

        private void Awake()
        {
            if (_labelText == null)
                Debug.LogError("[ClientItemView] Label Text is not assigned!");

            if (_pointsText == null)
                Debug.LogError("[ClientItemView] Points Text is not assigned!");

            if (_button == null)
                Debug.LogError("[ClientItemView] Button is not assigned!");
        }

        public void Setup(ClientData client, Action onClick)
        {
            if (client == null)
            {
                Debug.LogError("[ClientItemView] Cannot setup - client data is null!");
                return;
            }

            _onClick = onClick;

            // Set text values
            if (_labelText != null)
                _labelText.text = client.label;

            if (_pointsText != null)
                _pointsText.text = $"{client.points} pts";

            // Subscribe to button click
            if (_button != null)
            {
                _button.onClick.RemoveAllListeners();
                _button.onClick.AddListener(OnButtonClick);
            }
        }

        private void OnDestroy()
        {
            if (_button != null)
                _button.onClick.RemoveListener(OnButtonClick);
        }

        private void OnButtonClick()
        {
            // Punch animation
            transform.DOPunchScale(Vector3.one * _punchScale, _punchDuration, 5, 0.5f);

            // Invoke callback
            _onClick?.Invoke();
        }
    }
}