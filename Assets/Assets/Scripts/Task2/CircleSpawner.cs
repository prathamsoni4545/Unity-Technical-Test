using UnityEngine;
using DG.Tweening;

namespace TechnicalTest.Task2
{
    public class CircleSpawner : MonoBehaviour
    {
        [SerializeField] private Circle _circlePrefab;
        [SerializeField] private int _minCircles = 5;
        [SerializeField] private int _maxCircles = 10;
        [SerializeField] private float _minCircleScale = 0.5f;
        [SerializeField] private float _maxCircleScale = 1.5f;
        [SerializeField] private float _spawnMargin = 1f;

        private Camera _mainCamera;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }

        public void SpawnCircles()
        {
            ClearExistingCircles();

            int circleCount = Random.Range(_minCircles, _maxCircles + 1);

            for (int i = 0; i < circleCount; i++)
            {
                SpawnSingleCircle(i * 0.05f);
            }
        }

        private void SpawnSingleCircle(float delay)
        {
            Vector3 spawnPosition = GetRandomSpawnPosition();
            Circle circle = Instantiate(_circlePrefab, spawnPosition, Quaternion.identity, transform);

            float scale = Random.Range(_minCircleScale, _maxCircleScale);
            circle.transform.localScale = Vector3.zero;

            circle.transform.DOScale(scale, 0.4f)
                .SetDelay(delay)
                .SetEase(Ease.OutBack);
        }

        private Vector3 GetRandomSpawnPosition()
        {
            float screenHeight = _mainCamera.orthographicSize * 2f;
            float screenWidth = screenHeight * _mainCamera.aspect;

            float x = Random.Range(-screenWidth / 2f + _spawnMargin, screenWidth / 2f - _spawnMargin);
            float y = Random.Range(-screenHeight / 2f + _spawnMargin, screenHeight / 2f - _spawnMargin);

            return new Vector3(x, y, 0f);
        }

        private void ClearExistingCircles()
        {
            // Unity 6.0 optimized method
            Circle[] existingCircles = FindObjectsByType<Circle>(FindObjectsSortMode.None);
            foreach (Circle circle in existingCircles)
            {
                Destroy(circle.gameObject);
            }
        }
    }
}