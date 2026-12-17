using UnityEngine;

// Step 5: simple selectable character looks using material colors.
// Replace these prototype colors with real character models/materials later.
public class CharacterAppearance : MonoBehaviour
{
    public Renderer[] bodyRenderers;
    public Color[] outfitColors = {
        new Color(0.18f, 0.34f, 0.52f),
        new Color(0.24f, 0.42f, 0.22f),
        new Color(0.48f, 0.22f, 0.16f)
    };

    public int SelectedLook { get; private set; }

    void Start() { ApplyLook(0); }

    public void ApplyLook(int index)
    {
        if (outfitColors == null || outfitColors.Length == 0) return;
        SelectedLook = Mathf.Clamp(index, 0, outfitColors.Length - 1);
        foreach (Renderer r in bodyRenderers)
        {
            if (!r) continue;
            // Use the renderer's instantiated material so shared assets aren't changed.
            r.material.color = outfitColors[SelectedLook];
        }
    }
}
