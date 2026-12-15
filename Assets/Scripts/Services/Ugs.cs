// Ugs.cs: starts Unity Gaming Services and signs the player in
using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using Unity.Services.RemoteConfig;
using UnityEngine;
using UnityEngine.UnityConsent;

public static class Ugs
{
    public static bool Online { get; private set; }

    public static async Task<bool> StartAsync()
    {
        try
        {
            var options = new InitializationOptions()
                .SetEnvironmentName("development");          // must match the Dashboard exactly
            await UnityServices.InitializeAsync(options);
            // Analytics consent. Granted at start, in development only:
            // the real consent screen (Settings toggle) comes in the privacy lesson.
            EndUserConsent.SetConsentState(new ConsentState { AnalyticsIntent = ConsentStatus.Granted });

            if (!AuthenticationService.Instance.IsSignedIn) // sign in only once
                await AuthenticationService.Instance.SignInAnonymouslyAsync();

            Debug.Log($"UGS: player {AuthenticationService.Instance.PlayerId}");
            Online = true;
        }
        catch (Exception e)                                  // offline is normal: play with the local save
        {
            Debug.LogWarning($"UGS offline: {e.Message}");
            Online = false;
        }
        return Online;
    }

    public static string PlayerId =>
        Online ? AuthenticationService.Instance.PlayerId : "offline";

    // "Save my progress": a username + password on the SAME player
    public static async Task<string> AddAccountAsync(string user, string pass)
    {
        try { await AuthenticationService.Instance.AddUsernamePasswordAsync(user, pass); return null; }
        catch (Exception e) { return e.Message; }
    }

    // "I have an account": leave the new anonymous player, sign in to the old one
    public static async Task<string> SignInAccountAsync(string user, string pass)
    {
        try
        {
            AuthenticationService.Instance.SignOut();
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(user, pass);
            Online = true;
            return null;
        }
        catch (Exception e)
        {
            await StartAsync();           // wrong password: back to the anonymous player
            return e.Message;
        }
    }

    struct UserAttributes { }   // empty for now: next week, who gets which value
    struct AppAttributes { }

    // After sign-in, before Home. Every value keeps the ScriptableObject value as its default.
    public static async Task LoadConfigAsync(EconomyConfig economy, HoopsConfig hoops)
    {
        if (!Online) return;                            // offline: keep the defaults
        try
        {
            await RemoteConfigService.Instance.FetchConfigsAsync(new UserAttributes(), new AppAttributes());
        }
        catch (Exception e) { Debug.LogWarning($"Config offline: {e.Message}"); return; }

        var rc = RemoteConfigService.Instance.appConfig;
        hoops.shotsPerLevel = rc.GetInt("shots_per_level", hoops.shotsPerLevel);
        hoops.levelSeconds  = rc.GetFloat("level_seconds", hoops.levelSeconds);
        SetPrice(economy, "Apple",    rc.GetInt("apple_price",    PriceOf(economy, "Apple")));
        SetPrice(economy, "Sandwich", rc.GetInt("sandwich_price", PriceOf(economy, "Sandwich")));
        SetPrice(economy, "Cake",     rc.GetInt("cake_price",     PriceOf(economy, "Cake")));
        Debug.Log($"Remote Config: shots {hoops.shotsPerLevel}, time {hoops.levelSeconds}");

        // Which Game Override group this player is in, and the cake price it gave them
        Services.Analytics?.ConfigAssigned(rc.assignmentId, PriceOf(economy, "Cake"));
    }

    static int PriceOf(EconomyConfig e, string name) =>
        Array.Find(e.shopItems, i => i.name == name)?.price ?? 0;

    static void SetPrice(EconomyConfig e, string name, int price)
    {
        var item = Array.Find(e.shopItems, i => i.name == name);
        if (item != null) item.price = price;
    }
}
