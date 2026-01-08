using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace TechnicalTest.Task2
{
    [RequireComponent(typeof(LineRenderer))]
    public class LineDrawer : MonoBehaviour
    {
        [SerializeField] private float _minDistanceBetweenPoints = 0.1f;
        [SerializeField] private float _lineWidth = 0.1f;
        [SerializeField] private Color _lineColor = Color.white;

        private LineRenderer _lineRenderer;
        private List<Vector3> _linePoints;
        private bool _isDrawing;
        private Camera _mainCamera;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _lineRenderer = GetComponent<LineRenderer>();
            _linePoints = new List<Vector3>();

            SetupLineRenderer();
        }

        private void SetupLineRenderer()
        {
            _lineRenderer.startWidth = _lineWidth;
            _lineRenderer.endWidth = _lineWidth;
            _lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            _lineRenderer.startColor = _lineColor;
            _lineRenderer.endColor = _lineColor;
            _lineRenderer.sortingOrder = 10;
            _lineRenderer.positionCount = 0;
        }

        private void Update()
        {
            // Mouse input
            if (Input.GetMouseButtonDown(0))
            {
                StartDrawing();
            }
            else if (Input.GetMouseButton(0) && _isDrawing)
            {
                ContinueDrawing();
            }
            else if (Input.GetMouseButtonUp(0) && _isDrawing)
            {
                FinishDrawing();
            }

            // Touch input for mobile
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    StartDrawing();
                }
                else if (touch.phase == TouchPhase.Moved && _isDrawing)
                {
                    ContinueDrawing();
                }
                else if (touch.phase == TouchPhase.Ended && _isDrawing)
                {
                    FinishDrawing();
                }
            }
        }

        private void StartDrawing()
        {
            _isDrawing = true;
            _linePoints.Clear();

            Vector3 mousePos = GetMouseWorldPosition();
            _linePoints.Add(mousePos);
            UpdateLineRenderer();
        }

        private void ContinueDrawing()
        {
            Vector3 mousePos = GetMouseWorldPosition();

            if (_linePoints.Count == 0 ||
                Vector3.Distance(mousePos, _linePoints[_linePoints.Count - 1]) >= _minDistanceBetweenPoints)
            {
                _linePoints.Add(mousePos);
                UpdateLineRenderer();
            }
        }

        private void FinishDrawing()
        {
            _isDrawing = false;
            CheckCircleCollisions();
            ClearLine();
        }

        private void UpdateLineRenderer()
        {
            _lineRenderer.positionCount = _linePoints.Count;
            _lineRenderer.SetPositions(_linePoints.ToArray());
        }

        private void CheckCircleCollisions()
        {
            // Unity 6.0 optimized method
            Circle[] circles = FindObjectsByType<Circle>(FindObjectsSortMode.None);

            foreach (Circle circle in circles)
            {
                if (IsLineIntersectingCircle(circle))
                {
                    circle.Disappear();
                }
            }
        }

        private bool IsLineIntersectingCircle(Circle circle)
        {
            if (_linePoints.Count < 2) return false;

            for (int i = 0; i < _linePoints.Count - 1; i++)
            {
                Vector2 lineStart = _linePoints[i];
                Vector2 lineEnd = _linePoints[i + 1];

                if (IsLineSegmentIntersectingCircle(lineStart, lineEnd, circle))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsLineSegmentIntersectingCircle(Vector2 lineStart, Vector2 lineEnd, Circle circle)
        {
            int segments = 10;
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                Vector2 point = Vector2.Lerp(lineStart, lineEnd, t);

                if (circle.IsPointInside(point))
                {
                    return true;
                }
            }

            return false;
        }

        private void ClearLine()
        {
            // Create instance material (important!)
            Material mat = _lineRenderer.material;

            mat.DOFade(0f, 0.3f).OnComplete(() =>
            {
                _linePoints.Clear();
                _lineRenderer.positionCount = 0;

                // Reset color alpha
                Color c = _lineColor;
                c.a = 1f;
                _lineRenderer.startColor = c;
                _lineRenderer.endColor = c;

                mat.color = c;
            });
        }


        private Vector3 GetMouseWorldPosition()
        {
            Vector3 mousePos;

            if (Input.touchCount > 0)
            {
                mousePos = Input.GetTouch(0).position;
            }
            else
            {
                mousePos = Input.mousePosition;
            }

            mousePos.z = Mathf.Abs(_mainCamera.transform.position.z);
            return _mainCamera.ScreenToWorldPoint(mousePos);
        }
    }
}