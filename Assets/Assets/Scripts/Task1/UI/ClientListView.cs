using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TechnicalTest.Task1.Data;
using DG.Tweening;

namespace TechnicalTest.Task1.UI
{
    public class ClientListView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _contentContainer;
        [SerializeField] private ClientItemView _itemPrefab;
        [SerializeField] private ScrollRect _scrollRect;

        [Header("Animation Settings")]
        [SerializeField] private float _itemFadeInDuration = 0.3f;
        [SerializeField] private float _itemStaggerDelay = 0.05f;

        public event Action<ClientData> OnClientClicked;

        private List<ClientItemView> _activeItems = new List<ClientItemView>();

        private void Awake()
        {
            if (_contentContainer == null)
                Debug.LogError("[ClientListView] Content Container is not assigned!");

            if (_itemPrefab == null)
                Debug.LogError("[ClientListView] Item Prefab is not assigned!");

            if (_scrollRect == null)
                Debug.LogError("[ClientListView] Scroll Rect is not assigned!");
        }

        public void DisplayClients(List<ClientData> clients)
        {
            Debug.Log($"[ClientListView] Displaying {clients.Count} clients");

            ClearList();

            if (clients == null || clients.Count == 0)
            {
                Debug.LogWarning("[ClientListView] No clients to display");
                return;
            }

            for (int i = 0; i < clients.Count; i++)
            {
                CreateClientItem(clients[i], i);
            }

            // Reset scroll to top
            if (_scrollRect != null)
            {
                _scrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private void CreateClientItem(ClientData client, int index)
        {
            if (_itemPrefab == null || _contentContainer == null)
            {
                Debug.LogError("[ClientListView] Cannot create item - prefab or container is null!");
                return;
            }

            ClientItemView item = Instantiate(_itemPrefab, _contentContainer);
            item.Setup(client, () => OnClientClicked?.Invoke(client));
            _activeItems.Add(item);

            // Fade in animation with stagger
            CanvasGroup canvasGroup = item.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = item.gameObject.AddComponent<CanvasGroup>();

            canvasGroup.alpha = 0f;
            float delay = index * _itemStaggerDelay;
            canvasGroup.DOFade(1f, _itemFadeInDuration)
                .SetDelay(delay)
                .SetEase(Ease.OutQuad);
        }

        private void ClearList()
        {
            foreach (var item in _activeItems)
            {
                if (item != null)
                    Destroy(item.gameObject);
            }
            _activeItems.Clear();
        }

        private void OnDestroy()
        {
            ClearList();
        }
    }
}