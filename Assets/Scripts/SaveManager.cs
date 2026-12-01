using System;
using System.IO;
using UnityEngine;


[Serializable]
public class SaveData<T>
{
    [SerializeField] public T data;

    public SaveData(T data)
    {
        this.data = data;
    }
}


public static class SaveManager
{
    private static string SavePath =>
        Application.persistentDataPath;

    public static void Save<T>(string fileName, T data)
    {
        SaveData<T> saveData = new SaveData<T>(data);

        string json = JsonUtility.ToJson(saveData);

        string path = Path.Combine(SavePath, fileName);

        File.WriteAllText(path, json);

        Debug.Log($"Saved: {path}");
    }

    public static T Load<T>(string fileName)
    {
        string path = Path.Combine(SavePath, fileName);
        
        if (!File.Exists(path))
        {
            Debug.LogWarning($"Save file not found: {fileName}");
            return default;
        } else if (File.GetCreationTime(path) < new DateTime(2026, 12, 1))
        {
            Debug.LogWarning($"Save file too old: {fileName} so it got deleted");
            File.Delete(path);
            return default;
        }

        string json = File.ReadAllText(path);

        SaveData<T> saveData = JsonUtility.FromJson<SaveData<T>>(json);

        return saveData.data;
    }

    public static void Load<T>(string fileName, out T data)
    {
        data = Load<T>(fileName);
    }
}