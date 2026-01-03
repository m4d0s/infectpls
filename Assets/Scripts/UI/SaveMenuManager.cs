using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SaveMenuManager : MonoBehaviour
{
    public static SaveMenuManager Instance;
    
    [Header("UI Panels")]
    public GameObject saveMenuPanel;
    public GameObject settingsMenuPanel;
    public GameObject mainMenuPanel;
    
    [Header("Save Menu UI")]
    public Transform saveSlotsContainer;
    public GameObject saveSlotPrefab;
    public Button autoSaveButton;
    public TextMeshProUGUI autoSaveButtonText;
    public Button backButton;
    public Button newGameButton;
    public Button continueButton;
    
    [Header("Layout Settings")]
    public int slotsPerRow = 3;
    public float slotSpacing = 10f;
    public float rowSpacing = 15f;
    public int maxSlots = 10;
    
    [Header("Settings Menu UI")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Dropdown graphicsQualityDropdown;
    public Toggle fullscreenToggle;
    public Dropdown resolutionDropdown;
    public Button applySettingsButton;
    public Button resetSettingsButton;
    public Button settingsBackButton;
    
    private List<GameObject> saveSlotObjects = new List<GameObject>();
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        InitializeButtons();
        HideAllMenus();
        
        // Показываем главное меню если мы в главной сцене
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            ShowMainMenu();
        }
    }
    
    private void InitializeButtons()
    {
        // Кнопки меню сохранений
        if (backButton != null) backButton.onClick.AddListener(HideSaveMenu);
        if (newGameButton != null) newGameButton.onClick.AddListener(StartNewGame);
        if (continueButton != null) continueButton.onClick.AddListener(LoadAutoSaveOrStartNew);
        if (autoSaveButton != null) autoSaveButton.onClick.AddListener(LoadAutoSave);
        
        // Кнопки настроек
        if (applySettingsButton != null) applySettingsButton.onClick.AddListener(ApplySettings);
        if (resetSettingsButton != null) resetSettingsButton.onClick.AddListener(ResetSettings);
        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(HideSettingsMenu);
    }
    
    public void ShowSaveMenu()
    {
        HideAllMenus();
        if (saveMenuPanel != null)
        {
            saveMenuPanel.SetActive(true);
            RefreshSaveSlots();
            UpdateAutoSaveButton();
        }
    }
    
    public void HideSaveMenu()
    {
        if (saveMenuPanel != null)
        {
            saveMenuPanel.SetActive(false);
        }
        ShowMainMenu();
    }
    
    public void ShowSettingsMenu()
    {
        HideAllMenus();
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(true);
            LoadSettingsToUI();
        }
    }
    
    public void HideSettingsMenu()
    {
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(false);
        }
        ShowMainMenu();
    }
    
    public void ShowMainMenu()
    {
        HideAllMenus();
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }
    
    private void HideAllMenus()
    {
        if (saveMenuPanel != null) saveMenuPanel.SetActive(false);
        if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
    }
    
    public void RefreshSaveSlots()
    {
        // Очищаем существующие слоты
        foreach (GameObject slot in saveSlotObjects)
        {
            Destroy(slot);
        }
        saveSlotObjects.Clear();
        
        // Получаем все сохранения
        List<SaveData> saves = SaveManager.Instance.GetAllSaves();
        
        // Создаем UI для каждого слота
        for (int i = 0; i < saves.Count; i++)
        {
            CreateSaveSlotUI(saves[i], i + 1);
        }
        
        // Располагаем слоты
        ArrangeSlots();
    }
    
    private void CreateSaveSlotUI(SaveData saveData, int slotNumber)
    {
        if (saveSlotPrefab == null || saveSlotsContainer == null)
        {
            Debug.LogError("Не настроен префаб слота сохранения или контейнер!");
            return;
        }
        
        GameObject slotObject = Instantiate(saveSlotPrefab, saveSlotsContainer);
        saveSlotObjects.Add(slotObject);
        
        // Находим компоненты в префабе
        TextMeshProUGUI titleText = slotObject.transform.Find("title")?.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI infoText = slotObject.transform.Find("additionalinfo")?.GetComponent<TextMeshProUGUI>();
        Button slotButton = slotObject.GetComponent<Button>();
        
        // Устанавливаем текст
        if (titleText != null)
        {
            if (saveData.saveName.Contains("Пустой слот"))
            {
                titleText.text = $"Слот {slotNumber} - Пустой";
                titleText.color = Color.gray;
            }
            else
            {
                titleText.text = $"Слот {slotNumber} - {saveData.saveName}";
                titleText.color = Color.white;
            }
        }
        
        if (infoText != null)
        {
            if (saveData.saveName.Contains("Пустой слот"))
            {
                infoText.text = "Нажмите для создания сохранения";
                infoText.color = Color.gray;
            }
            else
            {
                infoText.text = saveData.GetSaveInfo();
                infoText.color = Color.white;
            }
        }
        
        // Настраиваем кнопку
        if (slotButton != null)
        {
            slotButton.onClick.RemoveAllListeners();
            
            if (saveData.saveName.Contains("Пустой слот"))
            {
                slotButton.onClick.AddListener(() => SaveGame(slotNumber));
            }
            else
            {
                slotButton.onClick.AddListener(() => LoadGame(slotNumber));
            }
        }
    }
    
    private void ArrangeSlots()
    {
        if (saveSlotsContainer == null || saveSlotObjects.Count == 0) return;
        
        RectTransform containerRect = saveSlotsContainer.GetComponent<RectTransform>();
        if (containerRect == null) return;
        
        // Получаем размеры префаба, если они еще не получены
        GameObject firstSlot = saveSlotObjects[0];
        if (firstSlot == null) return;
        
        RectTransform slotRect = firstSlot.GetComponent<RectTransform>();
        if (slotRect == null) return;
        
        float slotWidth = slotRect.rect.width;
        float slotHeight = slotRect.rect.height;
        
        // Если размеры равны 0, используем стандартные значения
        if (slotWidth <= 0) slotWidth = 200f;
        if (slotHeight <= 0) slotHeight = 100f;
        
        int rows = Mathf.CeilToInt((float)saveSlotObjects.Count / slotsPerRow);
        
        float gridWidth = slotsPerRow * slotWidth + (slotsPerRow - 1) * slotSpacing;
        float gridHeight = rows * slotHeight + (rows - 1) * rowSpacing;
        
        // Устанавливаем размер контейнера
        containerRect.sizeDelta = new Vector2(gridWidth, gridHeight);
        
        float startX = -gridWidth / 2f + slotWidth / 2f;
        float startY = gridHeight / 2f - slotHeight / 2f;
        
        for (int i = 0; i < saveSlotObjects.Count; i++)
        {
            int row = i / slotsPerRow;
            int col = i % slotsPerRow;
            
            float xPos = startX + col * (slotWidth + slotSpacing);
            float yPos = startY - row * (slotHeight + rowSpacing);
            
            RectTransform currentSlotRect = saveSlotObjects[i].GetComponent<RectTransform>();
            if (currentSlotRect != null)
            {
                currentSlotRect.anchoredPosition = new Vector2(xPos, yPos);
            }
        }
    }
    
    private void UpdateAutoSaveButton()
    {
        if (autoSaveButton != null && autoSaveButtonText != null)
        {
            bool hasAutoSave = SaveManager.Instance.HasAutoSave();
            autoSaveButton.interactable = hasAutoSave;
            
            if (hasAutoSave)
            {
                SaveData autoSave = SaveManager.Instance.GetAutoSave();
                autoSaveButtonText.text = $"Автосохранение: {autoSave.GetFormattedSaveTime()}";
            }
            else
            {
                autoSaveButtonText.text = "Автосохранение: нет";
            }
        }
    }
    
    public void LoadGame(int slotNumber)
    {
        SaveData saveData = SaveManager.Instance.LoadGame(slotNumber);
        if (saveData != null)
        {
            SaveManager.Instance.ApplySaveData(saveData);
            SceneManager.LoadScene("Game");
        }
    }
    
    public void SaveGame(int slotNumber)
    {
        bool success = SaveManager.Instance.SaveGame(slotNumber);
        if (success)
        {
            RefreshSaveSlots();
            UpdateSlotAfterSave(slotNumber);
        }
    }
    
    private void DeleteSave(int slotNumber)
    {
        bool success = SaveManager.Instance.DeleteSave(slotNumber);
        if (success)
        {
            RefreshSaveSlots();
        }
    }
    
    private void UpdateSlotAfterSave(int slotNumber)
    {
        // Просто обновляем все слоты после сохранения
        RefreshSaveSlots();
    }
    
    private void LoadAutoSave()
    {
        SaveData autoSave = SaveManager.Instance.LoadAutoSave();
        if (autoSave != null)
        {
            SaveManager.Instance.ApplySaveData(autoSave);
            SceneManager.LoadScene("Game");
        }
    }
    
    private void LoadAutoSaveOrStartNew()
    {
        if (SaveManager.Instance.HasAutoSave())
        {
            LoadAutoSave();
        }
        else
        {
            StartNewGame();
        }
    }
    
    private void StartNewGame()
    {
        // Сбрасываем состояние игры
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartDay(1);
        }
        SceneManager.LoadScene("Game");
    }
    
    public void LoadSettingsToUI()
    {
        // Делегируем загрузку настроек в InGameMenuManager, если он есть
        if (InGameMenuManager.Instance != null)
        {
            InGameMenuManager.Instance.LoadSettingsToUI();
        }
        else if (SettingsManager.Instance != null)
        {
            // Fallback: прямая загрузка если InGameMenuManager недоступен
            LoadSettingsDirectly();
        }
    }
    
    private void LoadSettingsDirectly()
    {
        if (SettingsManager.Instance == null) return;
        
        // Сначала очищаем существующие слушатели
        ClearSettingsListeners();
        
        // Загружаем текущие настройки в UI
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = SettingsManager.Instance.masterVolume;
            masterVolumeSlider.onValueChanged.AddListener(SettingsManager.Instance.SetMasterVolume);
        }
        
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = SettingsManager.Instance.musicVolume;
            musicVolumeSlider.onValueChanged.AddListener(SettingsManager.Instance.SetMusicVolume);
        }
        
        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = SettingsManager.Instance.sfxVolume;
            sfxVolumeSlider.onValueChanged.AddListener(SettingsManager.Instance.SetSFXVolume);
        }
        
        if (graphicsQualityDropdown != null)
        {
            graphicsQualityDropdown.ClearOptions();
            graphicsQualityDropdown.AddOptions(new List<string>(QualitySettings.names));
            graphicsQualityDropdown.value = SettingsManager.Instance.graphicsQuality;
            graphicsQualityDropdown.onValueChanged.AddListener(SettingsManager.Instance.SetGraphicsQuality);
        }
        
        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = SettingsManager.Instance.fullscreen;
            fullscreenToggle.onValueChanged.AddListener(SettingsManager.Instance.SetFullscreen);
        }
        
        if (resolutionDropdown != null)
        {
            resolutionDropdown.ClearOptions();
            Resolution[] resolutions = SettingsManager.Instance.GetAvailableResolutions();
            List<string> resolutionOptions = new List<string>();
            
            for (int i = 0; i < resolutions.Length; i++)
            {
                resolutionOptions.Add(SettingsManager.Instance.GetResolutionString(i));
            }
            
            resolutionDropdown.AddOptions(resolutionOptions);
            resolutionDropdown.value = SettingsManager.Instance.resolutionIndex;
            resolutionDropdown.onValueChanged.AddListener(SettingsManager.Instance.SetResolution);
        }
    }
    
    private void ClearSettingsListeners()
    {
        if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.RemoveAllListeners();
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.RemoveAllListeners();
        if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.RemoveAllListeners();
        if (graphicsQualityDropdown != null) graphicsQualityDropdown.onValueChanged.RemoveAllListeners();
        if (fullscreenToggle != null) fullscreenToggle.onValueChanged.RemoveAllListeners();
        if (resolutionDropdown != null) resolutionDropdown.onValueChanged.RemoveAllListeners();
    }
    
    private void ApplySettings()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SaveSettings();
        }
    }
    
    private void ResetSettings()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.ResetToDefaults();
            LoadSettingsToUI();
        }
    }
    
    // Методы для вызова из UI кнопок
    public void OnSaveGameButtonClicked()
    {
        ShowSaveMenu();
    }
    
    public void OnLoadGameButtonClicked()
    {
        ShowSaveMenu();
    }
    
    public void OnSettingsButtonClicked()
    {
        ShowSettingsMenu();
    }
    
    public void OnQuitButtonClicked()
    {
        Application.Quit();
    }
}
