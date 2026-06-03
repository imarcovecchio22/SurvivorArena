using UnityEngine;
using TMPro;

/// <summary>
/// Se auto-inicializa al cargar cualquier escena.
/// Aplica la fuente Kenney (UITheme.fontBody) a todos los TextMeshProUGUI
/// que aún usen la fuente por defecto de TMP (LiberationSans SDF).
/// Los botones creados por UIFactory ya tienen el sprite correcto.
/// Los botones del inspector se estilizan con UIFactory.StyleButton desde sus controladores.
/// </summary>
public class UIStyleApplier : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoInit()
    {
        var go = new GameObject("[UIStyleApplier]");
        go.AddComponent<UIStyleApplier>();
    }

    private void Start()
    {
        ApplyFonts();
    }

    private void ApplyFonts()
    {
        var theme = UITheme.Instance;
        if (theme?.fontBody == null) return;

        foreach (var tmp in FindObjectsOfType<TextMeshProUGUI>(includeInactive: true))
        {
            // Solo sobreescribe si aún usa la fuente TMP por defecto
            if (tmp.font != null && tmp.font.name != "LiberationSans SDF") continue;
            tmp.font = theme.fontBody;
        }
    }
}
