using UnityEngine;
using UnityEngine.SceneManagement;

// Step 5: prototype front-end/menu flow using Unity's built-in immediate UI.
// It works without setting up Canvas objects. Replace with polished Canvas UI later.
public class GameFlowManager : MonoBehaviour
{
    public enum ScreenState { MainMenu, CharacterSelect, LandingSelect, Playing, Pause }

    [Header("Scene references")]
    public GameObject player;
    public CharacterAppearance characterAppearance;
    public IslandSpawnManager spawnManager;
    public ThirdPersonPlayer playerMovement;
    public WeaponController weapon;

    [Header("Match")]
    public int selectedLandingPoint;
    public string localMultiplayerNotice =
        "اللعب عبر Hotspot لم يُفعّل بعد. النسخة الحالية فردية أوفلاين.";

    private ScreenState state = ScreenState.MainMenu;
    private int selectedCharacter;
    private bool showNotice;
    private string noticeText = "";

    void Start()
    {
        if (!player && GameObject.FindGameObjectWithTag("Player"))
            player = GameObject.FindGameObjectWithTag("Player");
        if (player)
        {
            if (!characterAppearance) characterAppearance = player.GetComponent<CharacterAppearance>();
            if (!playerMovement) playerMovement = player.GetComponent<ThirdPersonPlayer>();
            if (!weapon) weapon = player.GetComponentInChildren<WeaponController>();
        }
        SetGameplayEnabled(false);
    }

    void Update()
    {
        if (state == ScreenState.Playing && Input.GetKeyDown(KeyCode.Escape))
            PauseGame();
        else if (state == ScreenState.Pause && Input.GetKeyDown(KeyCode.Escape))
            ResumeGame();
    }

    void SetGameplayEnabled(bool enabled)
    {
        if (playerMovement) playerMovement.enabled = enabled;
        if (weapon) weapon.enabled = enabled;
        Cursor.visible = !enabled;
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
    }

    public void StartSolo()
    {
        state = ScreenState.CharacterSelect;
        showNotice = false;
        SetGameplayEnabled(false);
    }

    public void SelectCharacter(int index)
    {
        selectedCharacter = Mathf.Clamp(index, 0, 2);
        if (characterAppearance) characterAppearance.ApplyLook(selectedCharacter);
    }

    public void GoToLandingSelect()
    {
        if (characterAppearance) characterAppearance.ApplyLook(selectedCharacter);
        state = ScreenState.LandingSelect;
    }

    public void StartMatch()
    {
        if (spawnManager && spawnManager.LandingPointCount > 0)
            spawnManager.SpawnPlayer(selectedLandingPoint);

        state = ScreenState.Playing;
        SetGameplayEnabled(true);
        Time.timeScale = 1f;
    }

    public void ShowLocalMultiplayerInfo()
    {
        noticeText = localMultiplayerNotice;
        showNotice = true;
    }

    public void PauseGame()
    {
        state = ScreenState.Pause;
        SetGameplayEnabled(false);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        state = ScreenState.Playing;
        SetGameplayEnabled(true);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        state = ScreenState.MainMenu;
        SetGameplayEnabled(false);
    }

    void OnGUI()
    {
        if (state == ScreenState.Playing) return;

        float scale = Mathf.Clamp(Screen.width / 900f, 0.65f, 1.25f);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1));
        float w = Screen.width / scale;
        float h = Screen.height / scale;

        GUI.color = new Color(0.035f, 0.07f, 0.10f, 0.94f);
        GUI.Box(new Rect(w * .12f, h * .08f, w * .76f, h * .84f), GUIContent.none);
        GUI.color = Color.white;

        GUIStyle title = new GUIStyle(GUI.skin.label) {
            fontSize = 38, alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f,.72f,.34f) }
        };
        GUIStyle button = new GUIStyle(GUI.skin.button) {
            fontSize = 22, fontStyle = FontStyle.Bold,
            fixedHeight = 58, wordWrap = true
        };
        GUIStyle label = new GUIStyle(GUI.skin.label) {
            fontSize = 20, alignment = TextAnchor.MiddleCenter,
            wordWrap = true
        };

        GUI.Label(new Rect(w*.18f,h*.12f,w*.64f,65), "دقدق  |  DAQDAQ BATTLE", title);

        if (state == ScreenState.MainMenu)
        {
            GUI.Label(new Rect(w*.2f,h*.27f,w*.6f,55), "معركة البقاء - أوفلاين", label);
            if (GUI.Button(new Rect(w*.28f,h*.40f,w*.44f,60), "ابدأ اللعب الفردي", button))
                StartSolo();
            if (GUI.Button(new Rect(w*.28f,h*.53f,w*.44f,60), "اللعب مع الأصحاب عبر Wi-Fi", button))
                ShowLocalMultiplayerInfo();
            if (GUI.Button(new Rect(w*.28f,h*.66f,w*.44f,55), "خروج", button))
                Application.Quit();
        }
        else if (state == ScreenState.CharacterSelect)
        {
            GUI.Label(new Rect(w*.2f,h*.25f,w*.6f,45), "اختار شكل الشخصية", label);
            string[] looks = { "المقاتل الأزرق", "حارس الغابة", "المقاتل الأحمر" };
            for (int i = 0; i < looks.Length; i++)
            {
                if (GUI.Button(new Rect(w*.25f,h*(.36f+i*.105f),w*.5f,52),
                    (selectedCharacter == i ? "✓ " : "") + looks[i], button))
                    SelectCharacter(i);
            }
            if (GUI.Button(new Rect(w*.28f,h*.72f,w*.44f,55), "التالي", button))
                GoToLandingSelect();
        }
        else if (state == ScreenState.LandingSelect)
        {
            GUI.Label(new Rect(w*.2f,h*.25f,w*.6f,50), "اختار منطقة الهبوط", label);
            int count = spawnManager ? spawnManager.LandingPointCount : 0;
            if (count == 0)
                GUI.Label(new Rect(w*.2f,h*.37f,w*.6f,60),
                    "أضف نقاط هبوط واربطها في IslandSpawnManager", label);
            else
            {
                for (int i = 0; i < count; i++)
                {
                    int index = i;
                    if (GUI.Button(new Rect(w*.25f,h*(.36f+i*.09f),w*.5f,48),
                        (selectedLandingPoint == i ? "✓ " : "") + "منطقة " + (i+1), button))
                        selectedLandingPoint = index;
                }
            }
            if (GUI.Button(new Rect(w*.28f,h*.73f,w*.44f,55), "ابدأ المعركة", button))
                StartMatch();
        }
        else if (state == ScreenState.Pause)
        {
            GUI.Label(new Rect(w*.2f,h*.28f,w*.6f,50), "اللعبة متوقفة", label);
            if (GUI.Button(new Rect(w*.28f,h*.43f,w*.44f,58), "متابعة", button)) ResumeGame();
            if (GUI.Button(new Rect(w*.28f,h*.56f,w*.44f,58), "القائمة الرئيسية", button)) ReturnToMenu();
        }

        if (showNotice)
        {
            GUI.color = new Color(.02f,.02f,.02f,.96f);
            GUI.Box(new Rect(w*.2f,h*.38f,w*.6f,h*.25f), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(w*.23f,h*.40f,w*.54f,h*.13f), noticeText, label);
            if (GUI.Button(new Rect(w*.38f,h*.54f,w*.24f,45), "حسناً", button))
                showNotice = false;
        }
    }
}
