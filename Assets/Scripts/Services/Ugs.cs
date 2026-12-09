// Ugs.cs: starts Unity Gaming Services and signs the player in
using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;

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
}
