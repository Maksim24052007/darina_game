using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class Game : MonoBehaviour
{
    [SerializeField] private long Score; //ИСПРАВЛЕНО: было 'score' стало 'Score'
    public long[] CostInt;
    private long ClickScore = 1;
    public long[] CostBonus;
    private long TotalBonus;

    public GameObject ShopPanel;
    public GameObject BONUSPANEL;
    public GameObject SettingsPanel;
    public GameObject AchievementsPanel;
    public Text[] CostText;
    public Text SCORE;

    private Save sv = new Save();

    [Header("Достижения")]
    private long Achievement1Max; //ИСПРАВЛЕНО: было 'Achievement1ax'

    private bool isAchievements1 = true;
    private bool isAchievements2 = true;
    private bool isAchievement2Get = false;
    private bool isAchievements3 = true;
    private bool isAchievement3Get = false;

    private bool isAchievements4 = true;
    private bool isAchievement4Get = false;
    private long TotalClicks = 0;
    public GameObject CowboyHatObject;

    public Text[] AchievementsText;
    public Text[] AchievementsCost;
    public Text Achievement1NameText;

    private const long ACHIEVEMENT_1_TARGET = 100_000L;

    private void Awake()
    {
        CostBonus = new long[1];
        CostInt = new long[2];

        if (PlayerPrefs.HasKey("SV"))
        {
            sv = JsonUtility.FromJson<Save>(PlayerPrefs.GetString("SV"));
            Score = sv.Score;
            ClickScore = sv.ClickScore;
            if (ClickScore <= 0) ClickScore = 1;

            Achievement1Max = sv.Achievement1Max; //теперь переменная существует
            isAchievements1 = sv.isAchievements1;
            isAchievements2 = sv.isAchievements2;
            isAchievement2Get = sv.isAchievement2Get;
            isAchievement3Get = sv.isAchievement3Get;
            isAchievements3 = sv.isAchievements3;
            isAchievements4 = sv.isAchievements4;
            isAchievement4Get = sv.isAchievement4Get;
            TotalClicks = sv.TotalClicks;

            if (sv.CostBonus != null && sv.CostBonus.Length == 1)
            {
                CostBonus[0] = sv.CostBonus[0];
                TotalBonus = CostBonus[0];
            }

            if (sv.CostInt != null && sv.CostInt.Length == 2)
            {
                CostInt[0] = Math.Max(500L, sv.CostInt[0]);
                CostInt[1] = Math.Max(50_000L, sv.CostInt[1]);
                CostText[0].text = CostInt[0] + "$";
                CostText[1].text = CostInt[1] + "$";
            }
        }
        else
        {
            // ===ИСПРАВЛЕНО: инициализация sv.Date при первом запуске ===
            CostInt[0] = 500L;
            CostInt[1] = 50_000L;
            CostBonus[0] = 0L;
            ClickScore = 1L;
            Achievement1Max = 0L;

            // КРИТИЧЕСКИ ВАЖНО: избегаем DateTime(0,0,0,...)
            DateTime now = DateTime.Now;
            sv.Date[0] = now.Year;
            sv.Date[1] = now.Month;
            sv.Date[2] = now.Day;
            sv.Date[3] = now.Hour;
            sv.Date[4] = now.Minute;
            sv.Date[5] = now.Second;
            // ===КОНЕЦ ИСПРАВЛЕНИЯ ===
        }
    }

    private void Start()
    {
        StartCoroutine(BonusShop());

        try
        {
            // ===ИСПРАВЛЕНО: проверка корректности даты ===
            int y = sv.Date[0], m = sv.Date[1], d = sv.Date[2];
            int h = sv.Date[3], min = sv.Date[4], s = sv.Date[5];

            // Минимально допустимые значения для DateTime
            if (y < 1 || y > 9999 || m < 1 || m > 12 || d < 1 || d > 31)
            {
                Debug.LogWarning("Невалидная дата в сохранении. Используем текущее время.");
                DateTime now = DateTime.Now;
                y = now.Year; m = now.Month; d = now.Day;
                h = now.Hour; min = now.Minute; s = now.Second;
            }

            DateTime dt = new DateTime(y, m, d, h, min, s);
            TimeSpan ts = DateTime.Now - dt;
            long offlineMinutes = (long)ts.TotalMinutes;

            if (offlineMinutes < 0)
            {
                Debug.LogWarning("Офлайн-время отрицательное. Пропуск.");
                offlineMinutes = 0;
            }

            Score += offlineMinutes * TotalBonus;
            Debug.Log($"Вы заработали: {offlineMinutes * TotalBonus}$ за {offlineMinutes} минут(ы)");
            // ===КОНЕЦ ИСПРАВЛЕНИЯ ===
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Ошибка при загрузке офлайн-дохода: " + ex.Message);
            // Игра продолжит работу без офлайн-дохода
        }
    }
    public void OnClickButton()
    {
        Score += ClickScore;

        if (isAchievements1 && Achievement1Max < ACHIEVEMENT_1_TARGET)
        {
            Achievement1Max++;
        }

        TotalClicks++;
        if (isAchievements4 && TotalClicks >= 10_000_000L)
            isAchievements4 = false;
    }

    private void Update()
    {
        if (SCORE == null)
        {
            Debug.LogError("Объект SCORE не привязан! Счетчик не будет обновляться.");
            return; // Прекратить выполнение метода, если ссылка не установлена
        }
        SCORE.text = Score + "$";

        if (Achievement1NameText != null)
            Achievement1NameText.text = "Нажмите " + Achievement1Max + "/" + ACHIEVEMENT_1_TARGET + " раз";

        // ===ИСПРАВЛЕНО: проверка на null и длину массивов ===
        if (AchievementsText != null && AchievementsText.Length >= 4)
        {
            if (!isAchievements1) AchievementsText[0].text = "Выполнено";
            if (!isAchievements2) AchievementsText[1].text = "Выполнено";
            if (!isAchievements3) AchievementsText[2].text = "Выполнено";
            if (!isAchievements4) AchievementsText[3].text = "Выполнено";
        }

        if (AchievementsCost != null && AchievementsCost.Length >= 4)
        {
            if (!isAchievements1) AchievementsCost[0].text = "Получено";
            if (isAchievement2Get) AchievementsCost[1].text = "Получено";
            if (isAchievement3Get) AchievementsCost[2].text = "Получено";
            if (isAchievement4Get) AchievementsCost[3].text = "Получено";
        }
        // ===КОНЕЦ ИСПРАВЛЕНИЯ ===
    }

    public void ShowAndHideShopPanel() => ShopPanel.SetActive(!ShopPanel.activeSelf);
    public void ShowAndHideBONUSPANEL() => BONUSPANEL.SetActive(!BONUSPANEL.activeSelf);
    public void ShowAndHideSettingsPanel() => SettingsPanel.SetActive(!SettingsPanel.activeSelf);
    public void ShowAndHideAchievementsPanel() => AchievementsPanel.SetActive(!AchievementsPanel.activeSelf);

    public void OnClickBuyLevel()
    {
        Debug.Log($"[BuyLevel] Score: {Score}, Price: {CostInt[0]}");
        if (Score >= CostInt[0])
        {
            Score -= CostInt[0];
            ClickScore *= 2;
            CostInt[0] *= 5L;
            CostText[0].text = CostInt[0] + "$";
            Debug.Log("Улучшение клика куплено!");
        }
        else
        {
            Debug.Log("Недостаточно средств для покупки улучшения клика!");
        }
    }

    public void OnClickBuyBonusShop()
    {
        Debug.Log($"[BuyBonus] Score: {Score}, Price: {CostInt[1]}");
        if (Score >= CostInt[1])
        {
            Score -= CostInt[1];
            CostInt[1] *= 10L;
            CostBonus[0] += 1;
            TotalBonus = CostBonus[0];
            CostText[1].text = CostInt[1] + "$";
            isAchievements3 = false;
            Debug.Log("Пассивный доход увеличен!");
        }
        else
        {
            Debug.Log("Недостаточно средств для покупки пассивного дохода!");
        }
    }

    IEnumerator BonusShop()
    {
        while (true)
        {
            yield return new WaitForSeconds(60f);
            Score += TotalBonus;
        }
    }

    private void SaveGame()
    {
        sv.Score = Score;
        sv.ClickScore = ClickScore;
        sv.CostBonus = new long[] { CostBonus[0] };
        sv.CostInt = new long[] { CostInt[0], CostInt[1] };
        sv.Achievement1Max = Achievement1Max;
        sv.isAchievements1 = isAchievements1;
        sv.isAchievements2 = isAchievements2;
        sv.isAchievement2Get = isAchievement2Get;
        sv.isAchievements3 = isAchievements3;
        sv.isAchievement3Get = isAchievement3Get;
        sv.isAchievements4 = isAchievements4;
        sv.isAchievement4Get = isAchievement4Get;
        sv.TotalClicks = TotalClicks;

        DateTime now = DateTime.Now;
        sv.Date[0] = now.Year;
        sv.Date[1] = now.Month;
        sv.Date[2] = now.Day;
        sv.Date[3] = now.Hour;
        sv.Date[4] = now.Minute;
        sv.Date[5] = now.Second;

        PlayerPrefs.SetString("SV", JsonUtility.ToJson(sv));
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private void OnApplicationPause(bool pause)
    {
        if (pause) SaveGame();
    }
#else
    private void OnApplicationQuit()
    {
        SaveGame();
    }
#endif

    public void OnClickAchievement1Button()
    {
        if (isAchievements1 && Achievement1Max >= ACHIEVEMENT_1_TARGET)
        {
            Score += 500L;
            isAchievements1 = false;
        }
    }

    public void OnClickAchievement2Button()
    {
        if (!isAchievements2 && !isAchievement2Get)
        {
            Score += 300L;
            isAchievement2Get = true;
        }
    }

    public void OnClickAchievement3Button()
    {
        if (!isAchievements3 && !isAchievement3Get)
        {
            Score += 600L;
            isAchievement3Get = true;
        }
    }

    public void OnClickAchievement4Button()
    {
        if (!isAchievements4 && !isAchievement4Get)
        {
            GiveCowboyHatToPlayer();
            isAchievement4Get = true;
        }
    }

    private void GiveCowboyHatToPlayer()
    {
        CowboyHatObject.SetActive(true);
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("SV");
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

[Serializable]
public class Save
{
    public long Score;
    public long ClickScore;
    public long[] CostInt;
    public long[] CostBonus;
    public int[] Date = new int[6];

    public bool isAchievements1;
    public bool isAchievements2;
    public bool isAchievement2Get;
    public bool isAchievements3;
    public bool isAchievement3Get;

    public long Achievement1Max;
    public bool isAchievements4;
    public bool isAchievement4Get;
    public long TotalClicks;
}