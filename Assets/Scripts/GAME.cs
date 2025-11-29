using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class Game : MonoBehaviour
{
    [SerializeField] int Score;
    public int[] CostInt;
    private int ClickScore = 1;
    public int[] CostBonus;
    private int TotalBonus;

    public GameObject ShopPanel;
    public GameObject BONUSPANEL;
    public GameObject SettingsPanel;
    public GameObject AchievementsPanel;


    public Text[] CostText;
    public Text SCORE;

    private Save sv = new Save();

    [Header("Достижения")]
    private int Achievement1Max;

    private bool isAchievements1 = true;
    private bool isAchievements2 = true;
    private bool isAchievement2Get = false;
    private bool isAchievements3 = true;
    private bool isAchievement3Get = false;

    public Text[] AchievementsText;
    public Text[] AchievementsCost;
    public Text Achievement1NameText;


    private void Awake()
    {
        if(PlayerPrefs.HasKey("SV"))
        {
            sv = JsonUtility.FromJson<Save>(PlayerPrefs.GetString("SV"));
            Score = sv.Score;
            ClickScore = sv.ClickScore;
            Achievement1Max = sv.Achievement1Max;
            isAchievements1 = sv.isAchievements1;

            isAchievements2 = sv.isAchievements2;
            isAchievement2Get = sv.isAchievement2Get;
            
            isAchievement3Get = sv.isAchievement3Get;
            isAchievements3 = sv.isAchievements3;

            for (int i = 0; i < 1; i++)
            {
                CostBonus[i] = sv.CostBonus[i];
                TotalBonus += sv.CostBonus[i];
            }

            for (int i = 0; i < 2; i++)
            {
                CostInt[i] = sv.CostInt[i];
                CostText[i].text = sv.CostInt[i] + "$"; 
            }
        }
    }

    private void Start()
    {
        StartCoroutine(BonusShop());
        DateTime dt = new DateTime(sv.Date[0], sv.Date[1], sv.Date[2], sv.Date[3], sv.Date[4], sv.Date[5]);
        TimeSpan ts = DateTime.Now - dt;
        Score += (int)ts.TotalSeconds * TotalBonus;
        print("Вы заработали: " + ((int)ts.TotalSeconds * TotalBonus) + "$");
    }


    public void OnClickButton()
    {
        Score += ClickScore;
        if (isAchievements1 == true && Achievement1Max < 100)
        {
            Achievement1Max++;
        }
    }

    private void Update()
    {
        SCORE.text = Score + "$";
        Achievement1NameText.text = "Нажмите " + Achievement1Max + "/100 раз";

        if (isAchievements1 == false)
        {
            AchievementsCost[0].text = "Получено";
        }

        if(Achievement1Max == 100)
        {
            AchievementsText[0].text = "Выполнено";
        }

        if (isAchievement2Get == true)
        {
            AchievementsCost[1].text = "Получено";
        }

        if (isAchievements2 == false)
        {
            AchievementsText[1].text = "Выполнено";
        }
        if (isAchievement3Get == true)
        {
            AchievementsCost[2].text = "Получено";
        }

        if (isAchievements3 == false)
        {
            AchievementsText[2].text = "Выполнено";
        }
    }

    public void ShowAndHideShopPanel()
    {
        ShopPanel.SetActive(!ShopPanel.activeSelf);
    }
    public void ShowAndHideBONUSPANEL()
    {
        BONUSPANEL.SetActive(!BONUSPANEL.activeSelf);
    }

    public void ShowAndHideSettingsPanel()
    {
        SettingsPanel.SetActive(!SettingsPanel.activeSelf);
    }
    public void ShowAndHideAchievementsPanel()
    {
        AchievementsPanel.SetActive(!AchievementsPanel.activeSelf);
    }

    public void OnClickBuyLevel()
    {
        if (Score >= CostInt[0])
        {
            Score -= CostInt[0];
            CostInt[0] *= 2;
            ClickScore *= 2;
            CostText[0].text = CostInt[0] + "$";
        }
    }

    public void OnClickBuyBonusShop()
    {
        if (Score >= CostInt[1])
        {
            Score -= CostInt[1];
            CostInt[1] *= 2;
            CostBonus[0] += 2;
            CostText[1].text = CostInt[1] + "$";
            isAchievements3 = false;
        }
    }
    IEnumerator BonusShop()
    {
        while (true)
        {
            Score += CostBonus[0];
            yield return new WaitForSeconds(1);
        }
    }
#if UNITY_ANDROID && !UNITY_EDITOR
    private void OnApplicationPause(bool pause)
    {
        if(pause)
        {
            sv.Score = Score;
            sv.ClickScore = ClickScore;
            sv.CostBonus = new int[1];
            sv.CostInt = new int[2];
            sv.Achievement1Max = Achievement1Max;
            sv.isAchievements1 = isAchievements1;
            sv.isAchievements2 = isAchievements2;
            sv.isAchievement2Get = isAchievement2Get;
            sv.isAchievement3Get = isAchievement3Get;
            sv.isAchievements3 = isAchievements3;

            for (int i = 0; i < 1; i++)
            {
                sv.CostBonus[i] = CostBonus[i];
            }

            for (int i = 0; i < 2; i++)
            {
                sv.CostInt[i] = CostInt[i];
            }

            sv.Date[0] = DateTime.Now.Year; sv.Date[1] = DateTime.Now.Month; sv.Date[2] = DateTime.Now.Day; sv.Date[3] = DateTime.Now.Hour; sv.Date[4] = DateTime.Now.Minute; sv.Date[5] = DateTime.Now.Second;

            PlayerPrefs.SetString("SV", JsonUtility.ToJson(sv));
        }
    }
#else

    private void OnApplicationQuit()
    {
        sv.Score = Score;
        sv.ClickScore = ClickScore;
        sv.CostBonus = new int[1];
        sv.CostInt = new int[2];
        sv.Achievement1Max = Achievement1Max;
        sv.isAchievements1 = isAchievements1;
        sv.isAchievements2 = isAchievements2;
        sv.isAchievement2Get = isAchievement2Get;

        sv.isAchievement3Get = isAchievement3Get;
        sv.isAchievements3 = isAchievements3;

        for (int i = 0; i < 1; i++)
        {
            sv.CostBonus[i] = CostBonus[i];
        }

        for (int i = 0; i < 2; i++)
        {
            sv.CostInt[i] = CostInt[i];
        }

        sv.Date[0] = DateTime.Now.Year; sv.Date[1] = DateTime.Now.Month; sv.Date[2] = DateTime.Now.Day; sv.Date[3] = DateTime.Now.Hour; sv.Date[4] = DateTime.Now.Minute; sv.Date[5] = DateTime.Now.Second;

        PlayerPrefs.SetString("SV", JsonUtility.ToJson(sv));
    }
#endif




    public void OnClickAchievement1Button()
    {
        if(isAchievements1 == true && Achievement1Max == 100)
        {
            Score += 5000;
            isAchievements1 = false;
        }
    }

    public void OnClickAchievement2Button()
    {
        if(isAchievements2 == false)
        {
            Score += 3000;
            isAchievements2 = false;
            isAchievement2Get = true;
        }
    }

    public void OnClickAchievement3Button()
    {
        if (isAchievements3 == false)
        {
            Score += 6000;
            isAchievements3 = false;
            isAchievement3Get = true;
        }
    }
}

[Serializable]
public class Save
{
    public int Score;
    public int ClickScore;
    public int[] CostInt;
    public int[] CostBonus;
    public int[] Date = new int[6];

    public bool isAchievements1;
    public bool isAchievements2;
    public bool isAchievement2Get;
    public bool isAchievements3;
    public bool isAchievement3Get;

    public int Achievement1Max;
}