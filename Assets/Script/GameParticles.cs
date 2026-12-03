using System;
using UnityEngine;

public sealed class GameParticles : MonoBehaviour
{
    [Serializable]
    private struct WorldEffect
    {
        public ParticleSystem prefab;
        [Tooltip("Offset from the event in world units.")]
        public Vector2 offset;
    }

    [Header("World Particles")]
    [SerializeField] private WorldEffect hit;
    [SerializeField] private WorldEffect pickup;
    [SerializeField] private WorldEffect death;
    [SerializeField] private WorldEffect landing;
    [Tooltip("Keeps the defeat particles inside the camera. Values are viewport fractions.")]
    [SerializeField] private Rect deathVisibleArea = new Rect(0.07f, 0.13f, 0.86f, 0.77f);

    [Header("Victory Screen")]
    [SerializeField] private RectTransform victory;

    private static GameParticles instance;

    public static void Prepare()
    {
        if (instance != null)
            return;

        var prefab = Resources.Load<GameObject>("ChromeheartEffects");
        if (prefab != null && prefab.TryGetComponent(out GameParticles effects))
            instance = Instantiate(effects);
        else
            Debug.LogError("ChromeheartEffects prefab is missing.");
    }

    public static void PlayHit(Vector3 point)
    {
        if (instance != null)
            instance.Spawn(instance.hit, point);
    }

    public static void PlayPickup(Vector3 point)
    {
        if (instance != null)
            instance.Spawn(instance.pickup, point);
    }

    public static void PlayLanding(Vector3 point)
    {
        if (instance != null)
            instance.Spawn(instance.landing, point);
    }

    public static void PlayDeath(Vector3 point)
    {
        if (instance == null)
            return;

        Camera camera = Camera.main;
        if (camera == null)
            camera = FindAnyObjectByType<Camera>();

        if (camera != null)
        {
            Rect area = instance.deathVisibleArea;
            Vector3 viewport = camera.WorldToViewportPoint(point);
            viewport.x = Mathf.Clamp(viewport.x, area.xMin, area.xMax);
            viewport.y = Mathf.Clamp(viewport.y, area.yMin, area.yMax);
            point = camera.ViewportToWorldPoint(viewport);
        }

        instance.Spawn(instance.death, point);
    }

    public static void PlayVictory(GameObject overlay)
    {
        if (instance != null && instance.victory != null && overlay.transform is RectTransform rect)
            Instantiate(instance.victory, rect, false).SetAsFirstSibling();
    }

    private void Spawn(WorldEffect effect, Vector3 point)
    {
        if (effect.prefab == null)
            return;

        var particles = Instantiate(effect.prefab, point + (Vector3)effect.offset,
            effect.prefab.transform.rotation, transform);
        particles.Play();
    }
}
