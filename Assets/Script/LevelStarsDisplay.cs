using System;
using UnityEngine;
using UnityEngine.UI;


public class LevelStarsDisplay : MonoBehaviour
{
    [Serializable]
    public class LevelStars
    {
        public Image[] stars = new Image[3];
    }

    [SerializeField] private LevelStars[] levels;

    [SerializeField] private Sprite fullStar;
    [SerializeField] private Sprite emptyStar;


    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (levels == null)
            return;

        SaveManager saveManager = SaveManager.Instance;

        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] == null || levels[i].stars == null)
                continue;

            string sceneName = LevelProgress.GetSceneName(i);
            LevelRecord record = saveManager != null
                ? saveManager.GetLevelRecord(sceneName)
                : null;

            int earned = record != null ? record.stars : 0;

            for (int s = 0; s < levels[i].stars.Length; s++)
            {
                Image star = levels[i].stars[s];

                if (star != null)
                    star.sprite = s < earned ? fullStar : emptyStar;
            }
        }
    }
}