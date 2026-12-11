using System;
using UnityEngine;
using UnityEngine.UI;

public class LevelStarsDisplay : MonoBehaviour
{
    // Три звезды одного уровня
    [Serializable]
    public class LevelStars
    {
        public Image[] stars = new Image[3];
    }

    [SerializeField] private LevelStars[] levels;


    [SerializeField] private Sprite fullStar;
    [SerializeField] private Sprite emptyStar;

    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.45f);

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

                if (star == null)
                    continue;

                bool isEarned = s < earned;
                star.sprite = isEarned ? fullStar : emptyStar;
                star.color = isEarned ? Color.white : emptyColor;
            }
        }
    }
}