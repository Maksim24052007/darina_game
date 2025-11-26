using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    [SerializeField] int Score;

    public GameObject ShopPanel;
    public GameObject BONUSPANEL;

    public Text SCORE;

    public void OnClickButton()
    {
        Score++;
    }

    private void Update()
    {
        SCORE.text = Score + "$";
    }

    public void ShowAndHideShopPanel()
    {
        ShopPanel.SetActive(!ShopPanel.activeSelf);
    }
    public void ShowAndHideBONUSPANEL()
    {
        BONUSPANEL.SetActive(!BONUSPANEL.activeSelf);
    }
}