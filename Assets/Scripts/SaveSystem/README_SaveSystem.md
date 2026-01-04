# Система сохранений и настроек

## Обзор

Создана полноценная система сохранений с автосохранением и меню настроек для игры.

## Компоненты

### 1. SaveData.cs

- Класс данных сохранения
- Содержит всё состояние игры и настроек
- Поддерживает сериализацию в JSON

### 2. SaveManager.cs

- Управление сохранениями (10 слотов + автосохранение)
- Автосохранение каждые 5 минут
- Быстрое сохранение/загрузка
- Удаление сохранений

### 3. SettingsManager.cs

- Управление аудио настройками
- Управление графикой и разрешением
- Сохранение настроек в PlayerPrefs

### 4. SaveMenuManager.cs

- UI для меню сохранений
- UI для меню настроек
- Интеграция с главным меню

## Настройка в Unity

### 1. Создайте GameObject'ы

- `SaveManager` - добавьте компонент SaveManager
- `SettingsManager` - добавьте компонент SettingsManager  
- `SaveMenuManager` - добавьте компонент SaveMenuManager

### 2. Настройте UI для меню сохранений

- Создайте панель `SaveMenuPanel`
- Добавьте контейнер `SaveSlotsContainer` для слотов
- Создайте префаб `SaveSlotPrefab` с элементами:
  - `SlotNameText` (TextMeshPro)
  - `SaveInfoText` (TextMeshPro)
  - `LoadButton`, `SaveButton`, `DeleteButton`
- Добавьте кнопку `AutoSaveButton` и `AutoSaveButtonText`
- Добавьте кнопки `BackButton`, `NewGameButton`, `ContinueButton`

### 3. Настройте UI для меню настроек

- Создайте панель `SettingsMenuPanel`
- Добавьте слайдеры: `MasterVolumeSlider`, `MusicVolumeSlider`, `SFXVolumeSlider`
- Добавьте `GraphicsQualityDropdown`, `FullscreenToggle`, `ResolutionDropdown`
- Добавьте кнопки `ApplySettingsButton`, `ResetSettingsButton`, `SettingsBackButton`

### 4. Настройте главное меню

- Создайте панель `MainMenuPanel`
- Добавьте кнопки для перехода к сохранениям и настройкам

## Горячие клавиши

- **F5** - Быстрое сохранение в слот 1
- **F9** - Быстрая загрузка из слота 1
- **N** - Следующий день (для тестов)
- **G** - Game Over (для тестов)

## Автосохранение

- Автосохранение каждые 5 минут (настраивается)
- Сохраняется в отдельный файл `autosave.json`
- Отдельный слот не виден в обычных сохранениях
- Можно загрузить через специальную кнопку

## Файлы сохранений

- Расположение: `Application.persistentDataPath/Saves/`
- Формат: JSON
- Имена: `slot_1.json`, `slot_2.json`, ..., `autosave.json`

## Интеграция с существующим кодом

### GameManager.cs

Добавлены методы:

- `QuickSave()` / `QuickLoad()` - быстрые операции
- `SaveToSlot(int slot)` / `LoadFromSlot(int slot)` - работа с конкретными слотами
- `IsTimerDayPublic(int day)` - публичный доступ к проверке таймера

### UIManager.cs

Интеграция через существующие методы обновления UI при загрузке сохранения.

## Использование

### В коде

```csharp
// Сохранить игру
SaveManager.Instance.SaveGame(1, "My Save");

// Загрузить игру
SaveData save = SaveManager.Instance.LoadGame(1);
if (save != null) {
    SaveManager.Instance.ApplySaveData(save);
}

// Автосохранение
SaveManager.Instance.AutoSave();

// Загрузить автосохранение
SaveData autoSave = SaveManager.Instance.LoadAutoSave();
```

### Из UI

- Вызовите `SaveMenuManager.Instance.ShowSaveMenu()` для показа меню сохранений
- Вызовите `SaveMenuManager.Instance.ShowSettingsMenu()` для показа настроек

## Настройки AudioMixer

Если используется AudioMixer:

1. Создайте микшер с параметрами:
   - `MasterVolume`
   - `MusicVolume`
   - `SFXVolume`
2. Назначьте в SettingsManager в поле `audioMixer`

## Разрешения экрана

Система автоматически получает все доступные разрешения и позволяет выбрать:

- Через dropdown в настройках
- Автоматически применяется при выборе
- Сохраняется в настройках

## Безопасность

- Все файлы сохранений проверяются на корректность
- Обработка ошибок при чтении/записи
- Автоматическое создание папки для сохранений
- Проверка на существование файлов перед операциями
