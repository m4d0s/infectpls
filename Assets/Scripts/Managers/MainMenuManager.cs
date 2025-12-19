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
        PlayerPrefs.SetInt("HasSave", 1);
        Debug.Log("Continue game");
        SceneManager.LoadScene("Game");
    }


    public void NewGame()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("Game"); // Game scene
    }

    public void OpenSaves()
    {
        Debug.Log("Open save menu");
        
        // TODO: Load saves scene
        SceneManager.LoadScene("Saves");
    }

    public void OpenSettings()
    {
        Debug.Log("Open settings");
            
        // TODO: Load settings scene
        
        SceneManager.LoadScene("Settings");
    }

    public void OpenLibrary()
    {
        Debug.Log("Open library");
        // TODO: Load library scene
        SceneManager.LoadScene("Library");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
