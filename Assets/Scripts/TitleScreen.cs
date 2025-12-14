using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    // Сюда перетащим SettingsPanel в редакторе
    public GameObject settingsPanel;

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Ошибка: SettingsPanel не назначена в Inspector!");
        }
    }

    public void PlayGame()
    {
        Debug.Log("Запускаем игру!");
        SceneManager.LoadScene("SampleScene");
    }
}