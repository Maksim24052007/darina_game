using UnityEngine;
using UnityEngine.EventSystems;

public class ClickArea : MonoBehaviour, IPointerClickHandler
{
    public CoinClickSpawner spawner;

    public void OnPointerClick(PointerEventData eventData)
    {
        spawner.SpawnAtUIPosition(eventData.position);
    }
}