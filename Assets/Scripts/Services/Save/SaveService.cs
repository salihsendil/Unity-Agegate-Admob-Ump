using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Zenject;

public class SaveService : IInitializable
{
    //File Path
#if UNITY_EDITOR
    private string savePath = Application.dataPath;
#else
    private string savePath = Application.persistentDataPath;
#endif


    private Dictionary<SaveType, object> dataMapping = new();



    public void Initialize()
    {
        InitializeMapping();
        Load();
    }

    private void InitializeMapping()
    {
        dataMapping[SaveType.UserData] = new UserData();
    }

    public void Save(SaveType saveType)
    {
        string filePath = Path.Combine(savePath, saveType.ToString() + ".json");

        if (!dataMapping.TryGetValue(saveType, out object obj))
            obj = new();

        string json = JsonUtility.ToJson(obj, true);
        File.WriteAllText(filePath, json);

#if UNITY_EDITOR
        AssetDatabase.Refresh();
#endif
    }

    private void Load()
    {
        foreach (var type in dataMapping.Keys)
        {
            string filePath = Path.Combine(savePath, type.ToString() + ".json");

            if (!File.Exists(filePath)) continue;

            string json = File.ReadAllText(filePath);
            object obj = dataMapping[type];
            JsonUtility.FromJsonOverwrite(json, obj);
        }
    }

    /// <summary>
    /// Gets data from the mapping.
    /// Returns null if the data is not found or the type does not match.
    /// Always check for null before using the returned value.
    /// </summary>
    /// <typeparam name="T">The data type.</typeparam>
    /// <param name="saveType">The save type.</param>
    /// <returns>The data or null.</returns>
    public T TryGetData<T>(SaveType saveType) where T : class
    {
        if (dataMapping.TryGetValue(saveType, out object value))
        {
            return value as T;
        }
        return null;
    }

    /// <summary>
    /// Updates existing data or adds new data to the mapping.
    /// </summary>
    /// <typeparam name="T">The data type.</typeparam>
    /// <param name="saveType">The save type.</param>
    /// <param name="newData">The new data to store.</param>
    public void UpdateData<T>(SaveType saveType, T newData) where T : class
    {
        if (dataMapping.ContainsKey(saveType))
        {
            dataMapping[saveType] = newData;
            return;
        }

        dataMapping.Add(saveType, newData);
    }
}