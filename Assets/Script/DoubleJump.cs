using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Player2D))]
public class DoubleJump : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private LevelData levelData;

    private int airJumpsLeft;

    void Awake()
    {
        if (levelData == null)
        {
            Debug.LogError("LevelData is not assigned on DoubleJump.", this);
            enabled = false;
        }
    }

    public void ResetAirJumps()
    {
        airJumpsLeft = levelData != null ? levelData.extraAirJumps : 0;
    }

    public bool TryConsumeAirJump(out float jumpForce)
    {
        jumpForce = 0f;
        if (!isActiveAndEnabled || airJumpsLeft <= 0)
            return false;

        airJumpsLeft--;
        jumpForce = levelData.airJumpForce;
        return true;
    }
}
