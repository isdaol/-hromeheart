using System;
using System.Collections.Generic;

using System.Collections.Generic;
[Serializable]
public class SaveData
{
    public int version;
    public int bestScore;
    public int unlockedLevelCount;
    public List<LevelTimeRecord> levelBestTimes = new List<LevelTimeRecord>();

    public string playerName;
    public int playerColor;
    public bool fullscreen;
    public bool musicEnabled;
    public float musicVolume;
    public float sfxVolume = 1f;
    public GameLanguage language = GameLanguage.English;
    public List<LevelRecord> levelRecords = new List<LevelRecord>();
}

[Serializable]
public class LevelTimeRecord
{
    public string sceneName;
    public int centiseconds;
}
