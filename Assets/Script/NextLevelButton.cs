using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class NextLevelButton : MonoBehaviour
{
    private int nextLevelIndex;
    private Player2D player;

    void Awake()
    {
        int levelIndex = gameObject.scene.buildIndex;
        nextLevelIndex = levelIndex + 1;
        player = FindAnyObjectByType<Player2D>();
        if (levelIndex < 0 || nextLevelIndex >= SceneManager.sceneCountInBuildSettings || player == null)
        {
            gameObject.SetActive(false);
            return;
        }

        GetComponent<Button>().onClick.AddListener(LoadNextLevel);
    }

    private void LoadNextLevel()
    {
        if (player != null)
            player.LeaveLevel(() => SceneManager.LoadScene(nextLevelIndex));
    }
}
