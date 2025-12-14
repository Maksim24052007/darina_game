using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FlyingCoin : MonoBehaviour
{
    public float duration = 0.6f;       // длительность анимации
    public float moveUpDistance = 150f; // на сколько пикселей вверх

    private RectTransform rect;
    private Image image;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        image = GetComponent<Image>();
    }

    public void StartAnimation()
    {
        StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        Vector2 startPos = rect.anchoredPosition;
        Vector2 endPos = startPos + Vector2.up * moveUpDistance;

        Color startColor = image.color;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float x = t / duration;

            // плавный ease-out
            float k = 1f - (1f - x) * (1f - x);

            rect.anchoredPosition = Vector2.Lerp(startPos, endPos, k);
            image.color = new Color(startColor.r, startColor.g, startColor.b, 1f - k);

            yield return null;
        }

        Destroy(gameObject);
    }
}