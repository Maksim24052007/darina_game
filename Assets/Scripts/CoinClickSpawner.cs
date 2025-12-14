using UnityEngine;

public class CoinClickSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public Canvas canvas;

    public void SpawnAtUIPosition(Vector2 screenPos)
    {
        RectTransform canvasRect = canvas.GetComponent<RectTransform>();

        GameObject coin = Instantiate(coinPrefab, canvas.transform, false);
        RectTransform coinRect = coin.GetComponent<RectTransform>();

        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPos,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out localPos
        );

        coinRect.anchoredPosition = localPos;

        // вот теперь стартуем анимацию, когда позиция уже правильная
        coin.GetComponent<FlyingCoin>().StartAnimation();
    }
}
