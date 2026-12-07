using System;
using TMPro;
using UnityEngine;

public sealed class LocalizedLabels : MonoBehaviour
{
    [Serializable]
    private struct Binding
    {
        public TMP_Text label;
        public string key;
    }

    [SerializeField] private Binding[] labels = Array.Empty<Binding>();

    private void OnEnable()
    {
        GameLocalization.LanguageChanged += Refresh;
        Refresh();
    }

    private void Start()
    {
        // The save manager may have loaded after this canvas was enabled.
        Refresh();
    }

    private void OnDisable()
    {
        GameLocalization.LanguageChanged -= Refresh;
    }

    private void Refresh()
    {
        foreach (var binding in labels)
        {
            if (binding.label != null && !string.IsNullOrEmpty(binding.key))
                binding.label.text = GameLocalization.Get(binding.key);
        }
    }
}
