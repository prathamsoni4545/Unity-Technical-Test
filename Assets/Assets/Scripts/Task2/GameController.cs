using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace TechnicalTest.Task2
{
    public class GameController : MonoBehaviour
    {
        [SerializeField] private CircleSpawner _circleSpawner;
        [SerializeField] private Button _restartButton;

        private void Start()
        {
            _restartButton.onClick.AddListener(OnRestartClicked);
            _circleSpawner.SpawnCircles();
        }

        private void OnDestroy()
        {
            _restartButton.onClick.RemoveListener(OnRestartClicked);
        }

        private void OnRestartClicked()
        {
            _restartButton.transform.DOPunchScale(Vector3.one * 0.1f, 0.3f, 5, 0.5f);
            _circleSpawner.SpawnCircles();
        }
    }
}