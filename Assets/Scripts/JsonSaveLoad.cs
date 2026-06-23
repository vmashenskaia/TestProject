using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using Formatting = Newtonsoft.Json.Formatting;

/// <summary>
/// Save/load utility for local persistent data
/// </summary>
public static class JsonSaveLoad
{
    static readonly JsonSerializerSettings Settings = new()
    {
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore
    };

    public static string GetPath(string fileName) =>
        Path.Combine(Application.persistentDataPath, fileName);

    public static bool Save<T>(string fileName, T data)
    {
        if (data == null)
            return false;

        try
        {
            var path = GetPath(fileName);
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var json = JsonConvert.SerializeObject(data, Settings);
            var tempPath = path + ".tmp";
            File.WriteAllText(tempPath, json, Encoding.UTF8);
            File.Copy(tempPath, path, overwrite: true);
            File.Delete(tempPath);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[JsonSaveLoad] Save failed: {fileName}\n{e}");
            return false;
        }
    }

    public static T Load<T>(string fileName, T defaultValue = default) where T : class, new()
    {
        var path = GetPath(fileName);
        if (!File.Exists(path))
            return defaultValue ?? new T();

        try
        {
            var json = File.ReadAllText(path, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json))
                return defaultValue ?? new T();

            var data = JsonConvert.DeserializeObject<T>(json, Settings);
            return data ?? defaultValue ?? new T();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[JsonSaveLoad] Load failed, using default: {fileName}\n{e}");
            return defaultValue ?? new T();
        }
    }

    public static bool TryLoad<T>(string fileName, out T data, T defaultValue = default) where T : class, new()
    {
        var path = GetPath(fileName);
        var existed = File.Exists(path);
        data = Load(fileName, defaultValue);
        return existed;
    }

    public static void Delete(string fileName)
    {
        var path = GetPath(fileName);
        if (File.Exists(path))
            File.Delete(path);
    }
}
