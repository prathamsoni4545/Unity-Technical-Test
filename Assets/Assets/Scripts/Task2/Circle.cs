using UnityEngine;
using DG.Tweening;

namespace TechnicalTest.Task2
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class Circle : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        private CircleCollider2D _circleCollider;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _circleCollider = GetComponent<CircleCollider2D>();

            CreateCircleSprite();
        }

        private void CreateCircleSprite()
        {
            if (_spriteRenderer.sprite == null)
            {
                Texture2D texture = new Texture2D(128, 128);
                Color[] colors = new Color[128 * 128];
                Vector2 center = new Vector2(64, 64);
                float radius = 60f;

                for (int y = 0; y < 128; y++)
                {
                    for (int x = 0; x < 128; x++)
                    {
                        float distance = Vector2.Distance(new Vector2(x, y), center);
                        colors[y * 128 + x] = distance <= radius ? Color.white : Color.clear;
                    }
                }

                texture.SetPixels(colors);
                texture.Apply();

                _spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
                _spriteRenderer.color = Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.8f, 1f);
            }
        }

        public void Disappear()
        {
            _circleCollider.enabled = false;

            Sequence sequence = DOTween.Sequence();
            sequence.Append(transform.DOScale(1.2f, 0.15f));
            sequence.Append(transform.DOScale(0f, 0.2f).SetEase(Ease.InBack));
            sequence.Join(_spriteRenderer.DOFade(0f, 0.2f));
            sequence.OnComplete(() => Destroy(gameObject));
        }

        public bool IsPointInside(Vector2 worldPoint)
        {
            if (!_circleCollider.enabled) return false;

            float distance = Vector2.Distance(transform.position, worldPoint);
            return distance <= _circleCollider.radius * transform.localScale.x;
        }
    }
}