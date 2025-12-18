using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    string savePath;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Application.persistentDataPath + "/save.json";
    }

    public void SaveGame(string nodeId)
    {
        SaveData data = new SaveData();
        data.sceneName = SceneManager.GetActiveScene().name;
        data.currentNodeId = nodeId;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        PlayerPrefs.SetInt("HasSave", 1);
        Debug.Log("Game saved at node: " + nodeId);
    }

    public SaveData LoadGame()
    {
        if (!HasSave())
            return null;

        string json = File.ReadAllText(savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        Debug.Log("Game loaded");
        return data;
    }


    public bool HasSave()
    {
        return File.Exists(savePath);
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
            File.Delete(savePath);

        PlayerPrefs.DeleteKey("HasSave");
    }
}
