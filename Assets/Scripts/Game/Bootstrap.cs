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
        Debug.Log("Bootstrap: services ready");
        SceneManager.LoadScene("Home");      // 3. only now: the first screen
    }

    // Checkpoint: app goes to background (Android rarely calls Quit)
    void OnApplicationPause(bool paused)
    {
        if (paused && Services.Save != null) _ = Services.Save.PushAsync();
    }
}