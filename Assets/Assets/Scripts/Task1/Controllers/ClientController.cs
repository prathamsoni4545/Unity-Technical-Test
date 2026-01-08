using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TechnicalTest.Task1.Data;
using TechnicalTest.Task1.Services;
using TechnicalTest.Task1.UI;

namespace TechnicalTest.Task1.Controllers
{
    public class ClientController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private ClientListView _clientListView;
        [SerializeField] private FilterDropdown _filterDropdown;
        [SerializeField] private ClientDetailPopup _detailPopup;

        [Header("Debug")]
        [SerializeField] private bool _enableDebugLogs = true;

        private IApiService _apiService;
        private List<ClientData> _allClients;
        private FilterType _currentFilter = FilterType.All;

        private void Awake()
        {
            _apiService = new ApiService(this);
            DebugLog("ClientController initialized");
        }

        private void Start()
        {
            // Validate references
            if (!ValidateReferences())
            {
                Debug.LogError("[ClientController] Missing required references! Check Inspector.");
                return;
            }

            // Subscribe to events
            _filterDropdown.OnFilterChanged += OnFilterChanged;
            _clientListView.OnClientClicked += ShowClientDetails;

            DebugLog("Event subscriptions complete");

            // Load data
            LoadClients();
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            if (_filterDropdown != null)
                _filterDropdown.OnFilterChanged -= OnFilterChanged;

            if (_clientListView != null)
                _clientListView.OnClientClicked -= ShowClientDetails;
        }

        private bool ValidateReferences()
        {
            bool isValid = true;

            if (_clientListView == null)
            {
                Debug.LogError("[ClientController] ClientListView is not assigned!");
                isValid = false;
            }

            if (_filterDropdown == null)
            {
                Debug.LogError("[ClientController] FilterDropdown is not assigned!");
                isValid = false;
            }

            if (_detailPopup == null)
            {
                Debug.LogError("[ClientController] DetailPopup is not assigned!");
                isValid = false;
            }

            return isValid;
        }

        private void LoadClients()
        {
            DebugLog("Starting to load clients from API...");

            _apiService.FetchClients(
                onSuccess: clients =>
                {
                    DebugLog($"Successfully loaded {clients.Count} clients");
                    _allClients = clients;
                    ApplyFilter();
                },
                onError: error =>
                {
                    Debug.LogError($"[ClientController] Failed to load clients: {error}");
                }
            );
        }

        private void OnFilterChanged(FilterType filterType)
        {
            DebugLog($"Filter changed to: {filterType}");
            _currentFilter = filterType;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_allClients == null)
            {
                DebugLog("Cannot apply filter - clients not loaded yet");
                return;
            }

            List<ClientData> filteredClients = _currentFilter switch
            {
                FilterType.Managers => _allClients.Where(c => c.isManager).ToList(),
                FilterType.NonManagers => _allClients.Where(c => !c.isManager).ToList(),
                _ => _allClients
            };

            DebugLog($"Applying filter: {_currentFilter}, Count: {filteredClients.Count}");
            _clientListView.DisplayClients(filteredClients);
        }


        private void ShowClientDetails(ClientData client)
        {
            DebugLog($"Showing details for client: {client.name}");
            _detailPopup.Show(client);
        }

        private void DebugLog(string message)
        {
            if (_enableDebugLogs)
            {
                Debug.Log($"[ClientController] {message}");
            }
        }
    }

    public enum FilterType
    {
        All,
        Managers,
        NonManagers
    }
}