using UnityEngine;

// Step 8: lightweight on-screen battle HUD and touch-friendly fire/reload buttons.
// Attach to a scene GameObject and assign the player Health and WeaponController.
public class CombatHUD : MonoBehaviour
{
    public Health playerHealth;
    public WeaponController weapon;
    public bool showTouchButtons = true;

    private GUIStyle titleStyle;
    private GUIStyle smallStyle;
    private GUIStyle buttonStyle;

    void Start()
    {
        if (!playerHealth)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) playerHealth = p.GetComponent<Health>();
        }

        if (!weapon)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) weapon = p.GetComponentInChildren<WeaponController>();
        }
    }

    void OnGUI()
    {
        float scale = Mathf.Clamp(Screen.width / 900f, 0.65f, 1.3f);
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        float w = Screen.width / scale;
        float h = Screen.height / scale;

        EnsureStyles();

        // Health panel
        float health = playerHealth ? playerHealth.CurrentHealth : 0f;
        float maxHealth = playerHealth ? Mathf.Max(1f, playerHealth.maxHealth) : 100f;
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.Box(new Rect(18, 18, 245, 76), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(30, 22, 210, 28), "الصحة  " + Mathf.CeilToInt(health) + " / " + Mathf.CeilToInt(maxHealth), smallStyle);
        GUI.color = new Color(0.18f, 0.18f, 0.18f, 1f);
        GUI.Box(new Rect(30, 57, 210, 18), GUIContent.none);
        GUI.color = health > 30f ? new Color(0.2f, 0.85f, 0.28f) : new Color(0.95f, 0.2f, 0.12f);
        GUI.Box(new Rect(32, 59, 206f * Mathf.Clamp01(health / maxHealth), 14), GUIContent.none);
        GUI.color = Color.white;

        // Hit confirmation marker: shown briefly only when a shot damages a Health target.
        if (weapon && Time.time - weapon.LastConfirmedHitTime < 0.22f)
        {
            float markerAlpha = 1f - Mathf.Clamp01((Time.time - weapon.LastConfirmedHitTime) / 0.22f);
            DrawHitMarker(new Vector2(w * 0.5f, h * 0.5f), 13f, 3f, markerAlpha);
        }

        // Ammo panel
        int ammo = weapon ? weapon.AmmoInMagazine : 0;
        int reserve = weapon ? weapon.reserveAmmo : 0;
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.Box(new Rect(w - 230, 18, 210, 68), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(w - 220, 28, 190, 44), "الذخيرة  " + ammo + "  |  " + reserve, titleStyle);

        if (showTouchButtons && weapon)
        {
            float fireW = 112f;
            float fireH = 76f;
            Rect fireRect = new Rect(w - fireW - 28f, h - fireH - 35f, fireW, fireH);
            if (GUI.Button(fireRect, "إطلاق", buttonStyle))
                weapon.FireButton();

            Rect reloadRect = new Rect(w - 250f, h - 92f, 115f, 58f);
            if (GUI.Button(reloadRect, "تعبئة R", buttonStyle))
                weapon.Reload();
        }

        if (playerHealth && health <= 0f)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.8f);
            GUI.Box(new Rect(w * 0.25f, h * 0.38f, w * 0.5f, 100f), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(w * 0.25f, h * 0.40f, w * 0.5f, 75f), "انتهت المعركة", titleStyle);
        }

        GUI.matrix = oldMatrix;
        GUI.color = Color.white;
    }

    void DrawHitMarker(Vector2 center, float radius, float thickness, float alpha)
    {
        Color old = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, alpha);
        float gap = 5f;
        GUI.Box(new Rect(center.x - radius, center.y - radius, radius - gap, thickness), GUIContent.none);
        GUI.Box(new Rect(center.x + gap, center.y - radius, radius - gap, thickness), GUIContent.none);
        GUI.Box(new Rect(center.x - radius, center.y + radius, radius - gap, thickness), GUIContent.none);
        GUI.Box(new Rect(center.x + gap, center.y + radius, radius - gap, thickness), GUIContent.none);
        GUI.color = old;
    }

    void EnsureStyles()
    {
        if (titleStyle != null) return;

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 25,
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };

        smallStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            alignment = TextAnchor.MiddleLeft,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };

        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 21,
            fontStyle = FontStyle.Bold,
            wordWrap = true
        };
    }
}