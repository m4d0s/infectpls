using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject continueButton;

    void Start()
    {
        if (!PlayerPrefs.HasKey("HasSave"))
        {
            continueButton.SetActive(false);
        }
    }

    public void ContinueGame()
    {
        SceneManager.LoadScene("Game");
    }


    public void NewGame()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("Game"); // сцена игры
    }

    public void OpenSaves()
    {
        Debug.Log("Открыть меню сохранений");
    }

    public void OpenSettings()
    {
        Debug.Log("Открыть настройки");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
