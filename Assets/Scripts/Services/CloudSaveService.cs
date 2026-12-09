// CloudSaveService.cs: local file first, Cloud Save at checkpoints
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UgsCloud = Unity.Services.CloudSave.CloudSaveService; // same name as our class

[Serializable] public class SaveEntry { public string key; public int value; }

[Serializable] public class SaveData
{
    public int version = 1;               // lets next month's game read this month's saves
    public string savedAt;
    public bool dirty;                    // local only: changes not yet in the cloud
    public List<SaveEntry> entries = new List<SaveEntry>();
}

public class CloudSaveService : ISaveService
{
    const string CloudKey = "progress";
    readonly string path = Path.Combine(Application.persistentDataPath, "save.json");
    readonly Dictionary<string, int> values = new Dictionary<string, int>();
    bool dirty, pushing;

    public event Action Changed;

    public int GetInt(string key, int fallback = 0) =>
        values.TryGetValue(key, out var v) ? v : fallback;

    public void SetInt(string key, int value)
    {
        values[key] = value;
        dirty = true;
        WriteLocal();                     // always, instantly, offline OK
    }

    public async Task LoadAsync()
    {
        ReadLocal();
        if (!Ugs.Online) return;          // offline: play with the local save
        if (dirty) { await PushAsync(); return; } // unsent local progress wins
        try
        {
            var items = await UgsCloud.Instance.Data.Player
                .LoadAsync(new HashSet<string> { CloudKey });
            if (items.TryGetValue(CloudKey, out var item))
            {
                FromData(item.Value.GetAs<SaveData>());
                WriteLocal();
            }                             // no key = a new player: keep local
        }
        catch (Exception e) { Debug.LogWarning($"Cloud load failed: {e.Message}"); }
    }

    public async Task PushAsync()
    {
        if (!dirty || pushing) return;
        if (!Ugs.Online && !await Ugs.StartAsync()) return; // still offline: stay dirty
        pushing = true;
        try
        {
            var data = new Dictionary<string, object> { { CloudKey, ToData(false) } };
            await UgsCloud.Instance.Data.Player.SaveAsync(data);
            dirty = false;
            WriteLocal();
            Debug.Log("Cloud save pushed");
        }
        catch (Exception e) { Debug.LogWarning($"Cloud push failed, retry later: {e.Message}"); }
        finally { pushing = false; }
    }

    public async Task ReplaceWithCloudAsync()
    {
        values.Clear();                   // the local save belonged to the previous player
        dirty = false;
        WriteLocal();
        await LoadAsync();                // not dirty now, so it loads the cloud
        Changed?.Invoke();                // screens redraw from the new player's save
    }

    SaveData ToData(bool withDirty)
    {
        var d = new SaveData { savedAt = DateTime.UtcNow.ToString("o"), dirty = withDirty };
        foreach (var kv in values) d.entries.Add(new SaveEntry { key = kv.Key, value = kv.Value });
        return d;
    }

    void FromData(SaveData d)
    {
        values.Clear();
        foreach (var e in d.entries) values[e.key] = e.value;
        dirty = d.dirty;
    }

    void WriteLocal() => File.WriteAllText(path, JsonUtility.ToJson(ToData(dirty)));

    void ReadLocal()
    {
        if (File.Exists(path)) FromData(JsonUtility.FromJson<SaveData>(File.ReadAllText(path)));
    }
}
