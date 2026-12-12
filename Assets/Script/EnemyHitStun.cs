using System.Collections;
using UnityEngine;

public class EnemyHitStun : MonoBehaviour
{
    [Header("Stun")]
    [Tooltip("Сколько секунд враг стоит на месте после попадания")]
    [SerializeField] private float stunDuration = 0.8f;

    [Tooltip("Сколько секунд после оглушения враг не может быть оглушён снова")]
    [SerializeField] private float stunImmunity = 0.5f;

    [Header("Hit Flash")]
    [SerializeField] private Color flashColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float flashInterval = 0.1f;

    private float stunnedUntil;
    private float immuneUntil;
    private SpriteRenderer[] renderers;
    private Color[] originalColors;
    private Coroutine flashRoutine;

    public bool IsStunned => Time.time < stunnedUntil;

    public static bool Stunned(Component enemy)
    {
        EnemyHitStun stun = enemy.GetComponent<EnemyHitStun>();
        return stun != null && stun.IsStunned;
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

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        if (Time.time < immuneUntil)
        {
            flashRoutine = StartCoroutine(FlashOnce());
            return;
        }

        stunnedUntil = Time.time + stunDuration;
        immuneUntil = stunnedUntil + stunImmunity;
        flashRoutine = StartCoroutine(FlashWhileStunned());
    }


    IEnumerator FlashWhileStunned()
    {
        bool red = true;

        while (IsStunned)
        {
            SetColor(red);
            red = !red;
            yield return new WaitForSeconds(flashInterval);
        }

        SetColor(false);
        flashRoutine = null;
    }


    IEnumerator FlashOnce()
    {
        SetColor(true);
        yield return new WaitForSeconds(flashInterval);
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