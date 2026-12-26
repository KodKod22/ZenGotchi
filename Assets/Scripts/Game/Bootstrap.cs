using UnityEngine;
using UnityEngine.SceneManagement;

// The only script in the Bootstrap scene, the first scene in the Scene List.
public class Bootstrap : MonoBehaviour
{
    [SerializeField] EconomyConfig economy;  // drag Assets/Config/EconomyConfig here
    [SerializeField] HoopsConfig hoops;      // drag Assets/Config/HoopsConfig here

    async void Start()
    {
        DontDestroyOnLoad(gameObject);       // Services survives every scene change
        Application.targetFrameRate = 30;
        // Start every service here, in order
        await Ugs.StartAsync();              // 1. start UGS + sign in (false = offline, still fine)
        Services.Analytics = Ugs.Online ? new UgsAnalytics() : new DebugAnalytics();
        Services.Save = new CloudSaveService();
        await Services.Save.LoadAsync();     // 2. cloud if reachable, else local
        economy = Instantiate(economy);       // a copy: Remote Config never changes the asset
        hoops = Instantiate(hoops);
        await Ugs.LoadConfigAsync(economy, hoops);
        Services.Config = new ScriptableObjectConfigService(economy, hoops);
        Services.Settings = new SettingsService(Services.Save);
        Services.Study = new StudySchedule(Services.Save);
        Services.Sessions = new StudySessions(Services.Save, Services.Study, Services.Config);
#if UNITY_ANDROID && !UNITY_EDITOR
        Services.Haptics = new AndroidHaptics();
        Services.Notifications = new AndroidNotifications();
        Services.Ads = gameObject.AddComponent<AdMobAdsService>();   // a MonoBehaviour: needs Update and Invoke
#else
        Services.Haptics = new LogHaptics(); // the Editor has no Android Java
        Services.Notifications = new LogNotifications();
        Services.Ads = gameObject.AddComponent<DummyAdsService>();
#endif
        Services.Ads.Initialize();           // once, early: the first ad loads in the background
        gameObject.AddComponent<AppLifecycle>(); // saves when Android interrupts the game
        gameObject.AddComponent<ButtonHaptics>(); // a tick on every button
        Debug.Log("Bootstrap: services ready");
        SceneManager.LoadScene("Home");      // 3. only now: the first screen
    }
}