using System.Collections;
using UnityEngine;

// Обычный враг мигает, когда в него попала пуля игрока.
// Пока враг мигает, он оглушён: стоит на месте и не наносит урон.
public class EnemyHitFlash : MonoBehaviour
{
    [Header("Hit Flash")]
    [Tooltip("Сколько секунд враг мигает после попадания")]
    [SerializeField] private float flashDuration = 2f;

    [SerializeField] private Color flashColor = new Color(1f, 0.35f, 0.35f, 1f);

    [Tooltip("Как часто меняется цвет (секунды)")]
    [SerializeField] private float flashInterval = 0.1f;

    private SpriteRenderer[] renderers;
    private Color[] originalColors;
    private Coroutine flashRoutine;
    private float flashUntil;

    // Враг мигает = враг оглушён
    public bool IsStunned => Time.time < flashUntil;

    // Удобная проверка для скриптов врагов: EnemyHitFlash.Stunned(this)
    public static bool Stunned(Component enemy)
    {
        EnemyHitFlash flash = enemy.GetComponent<EnemyHitFlash>();
        return flash != null && flash.IsStunned;
    }

    void Awake()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].color;
    }

    public void TakeHit(Vector3 hitPosition)
    {
        GameParticles.PlayHit(hitPosition);

        // Новое попадание начинает мигание заново (снова 2 секунды)
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashUntil = Time.time + flashDuration;
        flashRoutine = StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        float endTime = Time.time + flashDuration;
        bool red = true;

        while (Time.time < endTime)
        {
            SetColor(red);
            red = !red;
            yield return new WaitForSeconds(flashInterval);
        }

        SetColor(false);
        flashRoutine = null;
    }

    void OnDisable()
    {
        // Если враг выключился посреди мигания — вернуть обычный цвет
        if (renderers != null)
            SetColor(false);

        flashRoutine = null;
    }

    void SetColor(bool flash)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
                renderers[i].color = flash ? flashColor : originalColors[i];
        }
    }
}
