using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class NextLevelButton : MonoBehaviour
{
    private bool loading;

    void Awake()
    {
        if (!HasNextLevel())
        {
            gameObject.SetActive(false);
            return;
        }

        GetComponent<Button>().onClick.AddListener(LoadNextLevel);
    }

    private static int NextSceneIndex()
    {
        return SceneManager.GetActiveScene().buildIndex + 1;
    }

    private static bool HasNextLevel()
    {
        return NextSceneIndex() < SceneManager.sceneCountInBuildSettings;
    }

    private void LoadNextLevel()
    {
        if (loading)
            return; 
        loading = true;

        int next = NextSceneIndex();

        System.Action load = () =>
        {
            Time.timeScale = 1f; 
            SceneManager.LoadScene(next);
        };

        if (!ReleaseAds.TryShowBetweenLevels(load))
            load();
    }
}
