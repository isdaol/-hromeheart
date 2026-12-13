using UnityEngine;
using TMPro;

public class PlayerProfile : MonoBehaviour
{
    public TextMeshProUGUI nameText;

    public Color[] colors = { Color.red, Color.blue, Color.green };

    public static void ShowNameAbove(SpriteRenderer sprite)
    {
        SaveManager saveManager = SaveManager.Instance;
        string playerName = saveManager != null ? saveManager.Data?.playerName?.Trim() : null;
        if (sprite == null || string.IsNullOrEmpty(playerName))
            return;

        GameObject label = new GameObject("Player Name", typeof(RectTransform), typeof(TextMeshPro));
        Bounds bounds = sprite.bounds;
        label.transform.position = new Vector3(sprite.transform.position.x, bounds.max.y + 0.15f, bounds.center.z);
        label.transform.SetParent(sprite.transform, true);

        TextMeshPro text = label.GetComponent<TextMeshPro>();
        text.rectTransform.pivot = new Vector2(0.5f, 0f);
        text.rectTransform.sizeDelta = new Vector2(4.8f, 0.65f);
        text.alignment = TextAlignmentOptions.Bottom;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.enableAutoSizing = true;
        text.fontSizeMin = 2.2f;
        text.fontSizeMax = 3.5f;
        text.richText = false;
        text.parseCtrlCharacters = false;
        text.color = Color.white;
        text.sortingLayerID = sprite.sortingLayerID;
        text.sortingOrder = sprite.sortingOrder + 1;

        Material outline = Resources.Load<Material>("Fonts & Materials/LiberationSans SDF - Outline");
        if (outline != null)
            text.fontSharedMaterial = outline;

        text.text = playerName;
    }

    void Start()
    {
        SaveManager saveManager = SaveManager.Instance;

        if (saveManager == null || saveManager.Data == null)
        {
            Debug.LogError("SaveManager data is not available.", this);
            return;
        }

        string playerName = saveManager.Data.playerName;

        if (string.IsNullOrEmpty(playerName))
            playerName = "Player";

        if (nameText != null)
            nameText.text = playerName;

        if (colors == null || colors.Length == 0)
        {
            Debug.LogError("No player colors are configured.", this);
            return;
        }

        int colorIndex = Mathf.Clamp(
            saveManager.Data.playerColor,
            0,
            colors.Length - 1
        );

        Renderer playerRenderer = GetComponent<Renderer>();

        if (playerRenderer == null)
        {
            Debug.LogError("Renderer is missing.", this);
            return;
        }

        playerRenderer.material.color = colors[colorIndex];
    }
}
