// PlayerPrefsSaveService.cs: today's "how", saved on the phone
using System;
using System.Threading.Tasks;
using UnityEngine;
public class PlayerPrefsSaveService : ISaveService
{
    public int GetInt(string key, int fallback = 0) => PlayerPrefs.GetInt(key, fallback);
    public void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();                  // write now: the phone may close us any time
    }
    public void SaveNow() => PlayerPrefs.Save();
    public Task LoadAsync() => Task.CompletedTask;   // nothing to load: PlayerPrefs is always ready
    public Task PushAsync() => Task.CompletedTask;   // no cloud here
    public Task ReplaceWithCloudAsync() => Task.CompletedTask;
    public event Action Changed { add { } remove { } }   // never fires: one player only
}
