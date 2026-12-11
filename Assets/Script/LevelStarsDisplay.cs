using System;
using TMPro;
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

    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.45f);

    [SerializeField] private TMP_Text totalStarsLabel;

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (levels == null)
            return;

        SaveManager saveManager = SaveManager.Instance;
        int totalEarned = 0;
        int totalPossible = 0;

        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] == null || levels[i].stars == null)
                continue;

            string sceneName = LevelProgress.GetSceneName(i);
            LevelRecord record = saveManager != null
                ? saveManager.GetLevelRecord(sceneName)
                : null;

            int earned = record != null ? record.stars : 0;

            totalEarned += Mathf.Min(earned, levels[i].stars.Length);
            totalPossible += levels[i].stars.Length;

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

        if (totalStarsLabel != null)
            totalStarsLabel.text = totalEarned + " / " + totalPossible;
    }
}