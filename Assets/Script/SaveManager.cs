using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private const int CurrentVersion = 1;

    public static SaveManager Instance { get; private set; }

    public SaveData Data { get; private set; }


    public string SaveFilePath
    {
        get
        {
            return Path.Combine(
                Application.persistentDataPath,
                "save.json"
            );
        }
    }

    private string TempFilePath
    {
        get { return SaveFilePath + ".tmp"; }
    }

    private string BackupFilePath
    {
        get { return Path.ChangeExtension(SaveFilePath, ".bak"); }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSave();
    }

    void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
            SaveNow();
    }

    void OnApplicationQuit()
    {
        SaveNow();
    }

    public void LoadSave()
    {
        // 1. Основной файл
        if (TryReadSave(SaveFilePath, out SaveData loadedData))
        {
            Data = loadedData;
            NormalizeData();
            return;
        }

        if (TryReadSave(BackupFilePath, out SaveData backupData))
        {
            Debug.LogWarning(
                "Main save file is missing or broken. " +
                "Progress restored from backup."
            );

            Data = backupData;
            NormalizeData();
            SaveNow();
            return;
        }

        if (!File.Exists(SaveFilePath) && !File.Exists(BackupFilePath))
        {
            if (TryReadPreviousProductSave(out SaveData previousData))
            {
                Data = previousData;
                NormalizeData();
            }
            else
            {
                Data = CreateDataFromOldPlayerPrefs();
            }

            SaveNow();
            return;
        }


        Debug.LogWarning(
            "Save file and backup are broken. Loading default data."
        );

        Data = CreateDefaultData();
        SaveNow();
    }

    private bool TryReadPreviousProductSave(out SaveData data)
    {
        data = null;
        string directory = Application.persistentDataPath;
        if (Path.GetFileName(directory) != "Chromeheart")
            return false;

        string parent = Path.GetDirectoryName(directory);
        if (string.IsNullOrEmpty(parent))
            return false;

        string previousDirectory = Path.Combine(parent, "My project (1)");
        return TryReadSave(Path.Combine(previousDirectory, "save.json"), out data) ||
               TryReadSave(Path.Combine(previousDirectory, "save.bak"), out data);
    }

    bool TryReadSave(string path, out SaveData data)
    {
        data = null;

        if (!File.Exists(path))
            return false;

        try
        {
            string json = File.ReadAllText(path);
            SaveData loadedData = new SaveData();
            JsonUtility.FromJsonOverwrite(json, loadedData);

            if (loadedData.version != CurrentVersion)
            {
                Debug.LogWarning(
                    "Save file is empty or has an unsupported version: " +
                    path
                );
                return false;
            }

            data = loadedData;
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                "Could not read save file " + path + ": " +
                exception.Message
            );
            return false;
        }
    }

    public void SaveNow()
    {
        if (Data == null)
            return;

        try
        {
            string directory = Path.GetDirectoryName(SaveFilePath);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string json = JsonUtility.ToJson(Data, true);

            
            File.WriteAllText(TempFilePath, json);

           
            if (File.Exists(SaveFilePath))
            {
                File.Copy(SaveFilePath, BackupFilePath, true);
                File.Delete(SaveFilePath);
            }

            File.Move(TempFilePath, SaveFilePath);

            Debug.Log("Save written to: " + SaveFilePath);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "Could not write save file: " + exception.Message
            );
        }
    }

    public LevelRecord GetLevelRecord(string sceneName)
    {
        if (Data == null || Data.levelRecords == null)
            return null;

        return Data.levelRecords.Find(
            record => record.sceneName == sceneName
        );
    }


    public void SaveLevelResult(string sceneName, int stars)
    {
        if (Data == null || string.IsNullOrEmpty(sceneName))
            return;

        stars = Mathf.Clamp(stars, 0, 3);
        LevelRecord record = GetLevelRecord(sceneName);

        if (record == null)
        {
            record = new LevelRecord
            {
                sceneName = sceneName,
                stars = stars
            };
            Data.levelRecords.Add(record);
            return;
        }

        record.stars = Mathf.Max(record.stars, stars);
    }

    public void ResetProgress()
    {
        if (Data == null)
            Data = CreateDefaultData();

        Data.bestScore = 0;
        Data.unlockedLevelCount = 1;
        Data.levelRecords.Clear();
        Data.levelBestTimes.Clear();

        SaveNow();
    }

    SaveData CreateDefaultData()
    {
        return new SaveData
        {
            version = CurrentVersion,
            bestScore = 0,
            unlockedLevelCount = 1,
            playerName = "",
            playerColor = 0,
            fullscreen = true,
            musicEnabled = true,
            musicVolume = 1f
        };
    }

    SaveData CreateDataFromOldPlayerPrefs()
    {
        return new SaveData
        {
            version = CurrentVersion,
            bestScore = 0,

            unlockedLevelCount = PlayerPrefs.GetInt(
                "UnlockedLevelCount",
                1
            ),

            playerName = PlayerPrefs.GetString(
                "PlayerName",
                ""
            ),

            playerColor = PlayerPrefs.GetInt(
                "PlayerColor",
                0
            ),

            fullscreen = PlayerPrefs.GetInt(
                "Fullscreen",
                1
            ) == 1,

            musicEnabled = PlayerPrefs.GetInt(
                "Music",
                1
            ) == 1,

            musicVolume = PlayerPrefs.GetFloat(
                "Volume",
                1f
            )
        };
    }

    void NormalizeData()
    {
        if (Data.playerName == null)
            Data.playerName = "";

        Data.bestScore = Mathf.Max(0, Data.bestScore);
        Data.unlockedLevelCount = Mathf.Max(1, Data.unlockedLevelCount);
        Data.levelBestTimes ??= new List<LevelTimeRecord>();
        Data.playerColor = Mathf.Clamp(Data.playerColor, 0, 2);
        Data.musicVolume = Mathf.Clamp01(Data.musicVolume);
        Data.sfxVolume = Mathf.Clamp01(Data.sfxVolume);

        if (Data.levelRecords == null)
            Data.levelRecords = new List<LevelRecord>();

        Data.levelRecords.RemoveAll(
            record => record == null || string.IsNullOrEmpty(record.sceneName)
        );

        foreach (LevelRecord record in Data.levelRecords)
            record.stars = Mathf.Clamp(record.stars, 0, 3);
    }
}