using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Persistent 1600s Colonial Sound & SFX Manager.
/// Auto-bootstraps across all scenes (MainMenu, SelectNation, Map01), manages BGM crossfades,
/// automatically binds wooden-click SFX to all UI Buttons/Toggles, and provides a compact
/// Mute toggle pill (shortcut: M).
/// </summary>
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private AudioSource bgmSource;
    private AudioSource sfxSource;

    private AudioClip bgmMainMenu;
    private AudioClip bgmGameplay;

    private AudioClip sfxClick;
    private AudioClip sfxUnitSelect;
    private AudioClip sfxMoveLand;
    private AudioClip sfxMoveShip;
    private AudioClip sfxCombat;
    private AudioClip sfxBuildTown;
    private AudioClip sfxGoldTrade;
    private AudioClip sfxCraft;
    private AudioClip sfxDiscovery;
    private AudioClip sfxTurnEnd;

    private bool isMuted = false;
    private float bgmVolume = 0.34f;
    private float sfxVolume = 0.72f;
    private float uiScanTimer = 0f;

    private readonly HashSet<Button> hookedButtons = new HashSet<Button>();
    private readonly HashSet<Toggle> hookedToggles = new HashSet<Toggle>();

    private TMP_Text muteLabelText;
    private GameObject cachedNewLandPanel;
    private GameObject cachedLandFirstPanel;
    private bool wasNewLandActive = false;
    private bool wasLandFirstActive = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoBootstrap()
    {
        if (Instance != null) return;
        GameObject go = new GameObject("SoundManager");
        go.AddComponent<SoundManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.volume = bgmVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;

        LoadClips();
        BuildMutePillOverlay();

        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
            ToggleMute();

        CheckDiscoveryPanels();

        uiScanTimer += Time.unscaledDeltaTime;
        if (uiScanTimer >= 1.25f)
        {
            uiScanTimer = 0f;
            HookSceneUIButtons();
        }
    }

    private void LoadClips()
    {
        bgmMainMenu   = Resources.Load<AudioClip>("Audio/bgm_main_menu");
        bgmGameplay   = Resources.Load<AudioClip>("Audio/bgm_gameplay");
        sfxClick      = Resources.Load<AudioClip>("Audio/sfx_ui_click");
        sfxUnitSelect = Resources.Load<AudioClip>("Audio/sfx_unit_select");
        sfxMoveLand   = Resources.Load<AudioClip>("Audio/sfx_move_land");
        sfxMoveShip   = Resources.Load<AudioClip>("Audio/sfx_move_ship");
        sfxCombat     = Resources.Load<AudioClip>("Audio/sfx_combat");
        sfxBuildTown  = Resources.Load<AudioClip>("Audio/sfx_build_town");
        sfxGoldTrade  = Resources.Load<AudioClip>("Audio/sfx_gold_trade");
        sfxCraft      = Resources.Load<AudioClip>("Audio/sfx_craft_produce");
        sfxDiscovery  = Resources.Load<AudioClip>("Audio/sfx_discovery");
        sfxTurnEnd    = Resources.Load<AudioClip>("Audio/sfx_turn_end");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        hookedButtons.Clear();
        hookedToggles.Clear();
        cachedNewLandPanel = null;
        cachedLandFirstPanel = null;
        wasNewLandActive = false;
        wasLandFirstActive = false;
        HookSceneUIButtons();

        bool isGameplay = scene.name.Contains("Map");
        AudioClip targetBgm = isGameplay ? bgmGameplay : bgmMainMenu;
        if (targetBgm != null && bgmSource.clip != targetBgm)
        {
            bgmSource.clip = targetBgm;
            bgmSource.volume = isMuted ? 0f : bgmVolume;
            bgmSource.Play();
        }
        else if (targetBgm != null && !bgmSource.isPlaying)
        {
            bgmSource.volume = isMuted ? 0f : bgmVolume;
            bgmSource.Play();
        }
    }

    private void CheckDiscoveryPanels()
    {
        if (cachedNewLandPanel == null)
        {
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas != null)
            {
                cachedNewLandPanel = canvas.transform.Find("NewLandPanel")?.gameObject;
                cachedLandFirstPanel = canvas.transform.Find("LandFirstTimePanel")?.gameObject;
            }
        }

        if (cachedNewLandPanel != null)
        {
            bool active = cachedNewLandPanel.activeInHierarchy;
            if (active && !wasNewLandActive)
                PlayDiscovery();
            wasNewLandActive = active;
        }

        if (cachedLandFirstPanel != null)
        {
            bool active = cachedLandFirstPanel.activeInHierarchy;
            if (active && !wasLandFirstActive)
                PlayDiscovery();
            wasLandFirstActive = active;
        }
    }

    private void HookSceneUIButtons()
    {
        Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include);
        foreach (Button btn in buttons)
        {
            if (btn == null) continue;
            if (hookedButtons.Add(btn))
                btn.onClick.AddListener(PlayClick);
        }

        Toggle[] toggles = Object.FindObjectsByType<Toggle>(FindObjectsInactive.Include);
        foreach (Toggle tog in toggles)
        {
            if (tog == null) continue;
            if (hookedToggles.Add(tog))
            {
                tog.onValueChanged.AddListener(isOn =>
                {
                    if (isOn) PlayClick();
                });
            }
        }
    }

    private void BuildMutePillOverlay()
    {
        GameObject canvasGo = new GameObject("SoundOverlayCanvas");
        canvasGo.transform.SetParent(transform, false);
        Canvas c = canvasGo.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 500;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        GameObject pill = new GameObject("SoundTogglePill");
        pill.transform.SetParent(canvasGo.transform, false);
        RectTransform rt = pill.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(16f, -12f);
        rt.sizeDelta = new Vector2(138f, 34f);

        Image bg = pill.AddComponent<Image>();
        bg.color = new Color(0.14f, 0.09f, 0.05f, 0.90f);
        Outline o = pill.AddComponent<Outline>();
        o.effectColor = new Color(0.76f, 0.58f, 0.28f, 0.92f);
        o.effectDistance = new Vector2(1.5f, -1.5f);

        Button btn = pill.AddComponent<Button>();
        btn.onClick.AddListener(ToggleMute);

        GameObject txtObj = new GameObject("Label");
        txtObj.transform.SetParent(pill.transform, false);
        RectTransform tRt = txtObj.AddComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.offsetMin = Vector2.zero;
        tRt.offsetMax = Vector2.zero;

        muteLabelText = txtObj.AddComponent<TextMeshProUGUI>();
        muteLabelText.text = "SFX: ON [M]";
        muteLabelText.fontSize = 14f;
        muteLabelText.fontStyle = FontStyles.Bold;
        muteLabelText.alignment = TextAlignmentOptions.Center;
        muteLabelText.color = new Color(0.97f, 0.84f, 0.48f, 1f);
        muteLabelText.raycastTarget = false;
    }

    public static void ToggleMute()
    {
        if (Instance == null) return;
        Instance.isMuted = !Instance.isMuted;
        Instance.bgmSource.volume = Instance.isMuted ? 0f : Instance.bgmVolume;
        Instance.sfxSource.volume = Instance.isMuted ? 0f : Instance.sfxVolume;
        if (Instance.muteLabelText != null)
            Instance.muteLabelText.text = Instance.isMuted ? "SFX: OFF [M]" : "SFX: ON [M]";
    }

    private void PlayOneShot(AudioClip clip, float scale = 1f, float pitchJitter = 0.04f)
    {
        if (isMuted || clip == null || sfxSource == null) return;
        sfxSource.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
        sfxSource.PlayOneShot(clip, sfxVolume * scale);
    }

    public static void PlayClick()      { Instance?.PlayOneShot(Instance.sfxClick, 0.65f, 0.05f); }
    public static void PlayUnitSelect() { Instance?.PlayOneShot(Instance.sfxUnitSelect, 0.70f, 0.04f); }
    public static void PlayMoveLand()   { Instance?.PlayOneShot(Instance.sfxMoveLand, 0.75f, 0.06f); }
    public static void PlayMoveShip()   { Instance?.PlayOneShot(Instance.sfxMoveShip, 0.80f, 0.05f); }
    public static void PlayCombat()     { Instance?.PlayOneShot(Instance.sfxCombat, 0.90f, 0.06f); }
    public static void PlayBuildTown()  { Instance?.PlayOneShot(Instance.sfxBuildTown, 0.90f, 0.03f); }
    public static void PlayGoldTrade()  { Instance?.PlayOneShot(Instance.sfxGoldTrade, 0.85f, 0.05f); }
    public static void PlayCraft()      { Instance?.PlayOneShot(Instance.sfxCraft, 0.80f, 0.04f); }
    public static void PlayDiscovery()  { Instance?.PlayOneShot(Instance.sfxDiscovery, 0.95f, 0.02f); }
    public static void PlayTurnEnd()    { Instance?.PlayOneShot(Instance.sfxTurnEnd, 0.75f, 0.02f); }
}
