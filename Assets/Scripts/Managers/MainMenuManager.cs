using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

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
    public GameObject saveMenuPanel; // Панели для главной сцены
    public GameObject settingsMenuPanel; // Панели для главной сцены
    public GameObject encyclopediaPanel; // Панель энциклопедии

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
        // Кнопка "Продолжить" зависит только от автосохранения (слот 0)
        if (SaveManager.Instance != null && SaveManager.Instance.HasAutoSave())
        {
            return true;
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
        // Кнопка "Продолжить" всегда загружает автосохранение (слот 1)
        if (SaveManager.Instance != null && SaveManager.Instance.HasAutoSave())
        {
            SaveData autoSave = SaveManager.Instance.LoadAutoSave();
            if (autoSave != null && !autoSave.saveName.Contains("Пустой слот"))
            {
                // Проверяем здоровье в сохранении
                if (autoSave.health <= 0)
                {
                    Debug.LogWarning("MainMenuManager: Автосохранение с 0 HP, начинаем новую игру");
                    NewGame();
                    return;
                }
                
                // Сохраняем данные для GameManager и загружаем сцену
                GameManager.pendingSaveData = autoSave;
                Debug.Log("MainMenuManager: Автосохранение сохранено для GameManager, загружаем сцену");
                SceneManager.LoadScene("Game");
                return;
            }
        }
        
        // Если нет автосохранения, начинаем новую игру
        Debug.LogWarning("MainMenuManager: Автосохранение не найдено, начинаем новую игру");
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
    
    public void LoadLastSave()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager не найден!");
            return;
        }
        
        SaveData lastSave = FindLastSave();
        if (lastSave != null)
        {
            // Проверяем здоровье в сохранении
            if (lastSave.health <= 0)
            {
                Debug.LogWarning("MainMenuManager: Последнее сохранение с 0 HP, начинаем новую игру");
                NewGame();
                return;
            }
            
            // Сохраняем данные для GameManager и загружаем сцену
            GameManager.pendingSaveData = lastSave;
            Debug.Log("MainMenuManager: Последнее сохранение сохранено для GameManager, загружаем сцену");
            SceneManager.LoadScene("Game");
        }
        else
        {
            Debug.LogWarning("Последнее сохранение не найдено!");
        }
    }
    
    private void CheckGameStateAfterLoad()
    {
        // Загружаем сцену игры сначала
        SceneManager.LoadScene("Game");
        
        // Проверяем здоровье после загрузки сцены
        StartCoroutine(CheckHealthAfterSceneLoad());
    }
    
    private System.Collections.IEnumerator CheckHealthAfterSceneLoad()
    {
        // Ждем загрузки сцены и инициализации GameManager
        yield return new WaitForSeconds(0.1f);
        
        int attempts = 0;
        while (GameManager.Instance == null && attempts < 10)
        {
            yield return new WaitForSeconds(0.1f);
            attempts++;
        }
        
        if (GameManager.Instance != null && GameManager.Instance.health <= 0)
        {
            Debug.LogWarning("MainMenuManager: Загрузка сохранения с 0 HP, возвращаем в главное меню");
            SceneManager.LoadScene("MainMenu");
        }
        else if (GameManager.Instance == null)
        {
            Debug.LogError("MainMenuManager: GameManager не найден после загрузки сцены");
        }
    }
    
    private SaveData FindLastSave()
    {
        SaveData lastSave = null;
        System.DateTime lastTime = System.DateTime.MinValue;
        
        // Проверяем автосохранение
        SaveData autoSave = SaveManager.Instance.GetAutoSave();
        if (autoSave != null && !autoSave.saveName.Contains("Пустой слот"))
        {
            lastSave = autoSave;
            lastTime = autoSave.saveTime;
        }
        
        // Проверяем обычные сохранения (слоты 2-9)
        for (int i = 2; i <= SaveManager.Instance.maxSaveSlots + 1; i++)
        {
            SaveData save = SaveManager.Instance.LoadGame(i);
            if (save != null && !save.saveName.Contains("Пустой слот") && save.saveTime > lastTime)
            {
                lastSave = save;
                lastTime = save.saveTime;
            }
        }
        
        return lastSave;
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
        
        // Показываем/скрываем панель энциклопедии
        if (encyclopediaPanel != null)
        {
            bool isActive = encyclopediaPanel.activeSelf;
            encyclopediaPanel.SetActive(!isActive);
            
            // Скрываем/показываем главное меню
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(isActive); // Показываем главное меню когда энциклопедия закрывается
                
            Debug.Log($"MainMenuManager: Энциклопедия {(isActive ? "скрыта" : "показана")}");
        }
        else
        {
            // Если панель не назначена, используем EncyclopediaManager
            if (EncyclopediaManager.Instance != null)
            {
                EncyclopediaManager.Instance.ToggleEncyclopedia();
                Debug.Log("MainMenuManager: EncyclopediaManager.ToggleEncyclopedia() вызван");
            }
            else
            {
                Debug.LogWarning("MainMenuManager: EncyclopediaPanel не назначен и EncyclopediaManager не найден!");
            }
        }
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
