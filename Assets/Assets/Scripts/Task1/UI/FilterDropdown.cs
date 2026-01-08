using System;
using UnityEngine;
using TMPro;
using TechnicalTest.Task1.Controllers;

namespace TechnicalTest.Task1.UI
{
    public class FilterDropdown : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TMP_Dropdown _dropdown;

        public event Action<FilterType> OnFilterChanged;

        private void Awake()
        {
            if (_dropdown == null)
                _dropdown = GetComponent<TMP_Dropdown>();

            SetupDropdown();
        }

        private void OnDestroy()
        {
            if (_dropdown != null)
                _dropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
        }

        private void SetupDropdown()
        {
            _dropdown.ClearOptions();

            _dropdown.AddOptions(new System.Collections.Generic.List<string>
            {
                "All Clients",
                "Managers Only",
                "Non-Managers"
            });

            _dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
            Debug.Log("[FilterDropdown] Dropdown setup complete");
        }

        private void OnDropdownValueChanged(int index)
        {
            FilterType filterType = (FilterType)index;
            Debug.Log($"[FilterDropdown] Filter changed to: {filterType}");
            OnFilterChanged?.Invoke(filterType);
        }

        // ✅ NEW METHOD
        public void SetInteractable(bool value)
        {
            if (_dropdown != null)
                _dropdown.interactable = value;
        }
    }
}
