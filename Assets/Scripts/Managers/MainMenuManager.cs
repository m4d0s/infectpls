using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject continueButton;
    public Button newGameButton;
    public Button continueGameButton;
    public Button loadGameButton;
    public Button settingsButton;
    public Button libraryButton;
    public Button exitButton;
    
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject saveMenuPanel;
    public GameObject settingsMenuPanel;

    void Start()
    {
        // Проверяем наличие автосохранения или обычных сохранений
        bool hasSaves = CheckForSaves();
        
        if (continueButton != null)
        {
            continueButton.SetActive(hasSaves);
        }
        
        if (continueGameButton != null)
        {
            continueGameButton.interactable = hasSaves;
        }
        
        // Настраиваем кнопки
        SetupButtons();
        
        // Показываем главное меню
        ShowMainMenu();
    }
    
    private void SetupButtons()
    {
        if (newGameButton != null)
            newGameButton.onClick.AddListener(NewGame);
            
        if (continueGameButton != null)
            continueGameButton.onClick.AddListener(ContinueGame);
            
        if (loadGameButton != null)
            loadGameButton.onClick.AddListener(OpenSaves);
            
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
            
        if (libraryButton != null)
            libraryButton.onClick.AddListener(OpenLibrary);
            
        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);
    }
    
    private bool CheckForSaves()
    {
        // Проверяем наличие автосохранения
        if (SaveManager.Instance != null && SaveManager.Instance.HasAutoSave())
        {
            return true;
        }
        
        // Проверяем наличие обычных сохранений
        if (SaveManager.Instance != null)
        {
            var saves = SaveManager.Instance.GetAllSaves();
            foreach (var save in saves)
            {
                if (!save.saveName.Contains("Пустой слот"))
                {
                    return true;
                }
            }
        }
        
        return false;
    }
    
    private void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (saveMenuPanel != null) saveMenuPanel.SetActive(false);
        if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
    }

    public void ContinueGame()
    {
        // Сначала пробуем загрузить автосохранение, если есть
        if (SaveManager.Instance != null && SaveManager.Instance.HasAutoSave())
        {
            SaveData autoSave = SaveManager.Instance.LoadAutoSave();
            if (autoSave != null)
            {
                SaveManager.Instance.ApplySaveData(autoSave);
                SceneManager.LoadScene("Game");
                return;
            }
        }
        
        // Если нет автосохранения, ищем последнее обычное сохранение
        if (SaveManager.Instance != null)
        {
            var saves = SaveManager.Instance.GetAllSaves();
            for (int i = 0; i < saves.Count; i++)
            {
                if (!saves[i].saveName.Contains("Пустой слот"))
                {
                    SaveData save = SaveManager.Instance.LoadGame(i + 1);
                    if (save != null)
                    {
                        SaveManager.Instance.ApplySaveData(save);
                        SceneManager.LoadScene("Game");
                        return;
                    }
                }
            }
        }
        
        // Если нет сохранений, начинаем новую игру
        NewGame();
    }

    public void NewGame()
    {
        // Сбрасываем состояние игры
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartDay(1);
        }
        SceneManager.LoadScene("Game");
    }

    public void OpenSaves()
    {
        Debug.Log("Open save menu");
        
        // Показываем меню сохранений в текущей сцене
        if (SaveMenuManager.Instance != null)
        {
            SaveMenuManager.Instance.ShowSaveMenu();
        }
        else
        {
            Debug.LogWarning("SaveMenuManager не найден! Убедитесь что он добавлен на сцену.");
        }
    }

    public void OpenSettings()
    {
        Debug.Log("Open settings");
        
        // Показываем меню настроек в текущей сцене
        if (SaveMenuManager.Instance != null)
        {
            SaveMenuManager.Instance.ShowSettingsMenu();
        }
        else
        {
            Debug.LogWarning("SaveMenuManager не найден! Убедитесь что он добавлен на сцену.");
        }
    }

    public void OpenLibrary()
    {
        Debug.Log("Open library");
        // TODO: Реализовать библиотеку микробов
        // SceneManager.LoadScene("Library");
    }

    public void ExitGame()
    {
        Debug.Log("Exit game");
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    
    public void BackToMainMenu()
    {
        ShowMainMenu();
    }
}
