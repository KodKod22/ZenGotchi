// CloudSaveService.cs: local file first, Cloud Save at checkpoints
// Conflict rule (DECISIONS.md): the save with more progress wins, measured by coinsEarned.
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
    const string EarnedKey = "coinsEarned"; // only goes up: our measure of progress
    readonly string path = Path.Combine(Application.persistentDataPath, "save.json");
    readonly Dictionary<string, int> values = new Dictionary<string, int>();
    bool dirty, pushing;
    bool checkedCloud;                    // compared with the cloud since this player signed in

    public event Action Changed;

    public int GetInt(string key, int fallback = 0) =>
        values.TryGetValue(key, out var v) ? v : fallback;

    public void SetInt(string key, int value)
    {
        if (key == "coins")               // every coin source passes here: count what was earned
        {
            int old = GetInt("coins");
            if (value > old) values[EarnedKey] = GetInt(EarnedKey) + (value - old);
        }
        values[key] = value;
        dirty = true;
        WriteLocal();                     // always, instantly, offline OK
    }

    public void SaveNow() => WriteLocal();

    public async Task LoadAsync()
    {
        ReadLocal();
        if (!Ugs.Online) return;          // offline: play with the local save
        try { await ResolveWithCloudAsync(); }
        catch (Exception e) { Debug.LogWarning($"Cloud load failed: {e.Message}"); }
    }

    public async Task PushAsync()
    {
        if (!dirty || pushing) return;
        if (!Ugs.Online && !await Ugs.StartAsync()) return; // still offline: stay dirty
        pushing = true;
        try
        {
            if (!checkedCloud) await ResolveWithCloudAsync(); // first contact after playing offline
            else await SendAsync();
        }
        catch (Exception e) { Debug.LogWarning($"Cloud push failed, retry later: {e.Message}"); }
        finally { pushing = false; }
    }

    public async Task ReplaceWithCloudAsync()
    {
        values.Clear();                   // the local save belonged to the previous player
        dirty = false;
        checkedCloud = false;
        WriteLocal();
        await LoadAsync();                // not dirty now, so the cloud wins
        Changed?.Invoke();                // screens redraw from the new player's save
    }

    // The conflict rule: compare the phone with the cloud, keep the save with more progress.
    async Task ResolveWithCloudAsync()
    {
        var items = await UgsCloud.Instance.Data.Player.LoadAsync(new HashSet<string> { CloudKey });
        checkedCloud = true;

        if (!items.TryGetValue(CloudKey, out var item))        // nothing in the cloud yet
        {
            if (dirty) await SendAsync();
            return;
        }

        var cloud = item.Value.GetAs<SaveData>();
        if (!dirty) { TakeCloud(cloud); return; }               // nothing new here: cloud is the truth

        int here = GetInt(EarnedKey), there = Earned(cloud);
        if (there > here)                                       // another phone got further
        {
            Debug.Log($"Conflict: cloud wins ({there} earned vs {here} here)");
            TakeCloud(cloud);
            Changed?.Invoke();
        }
        else                                                    // this phone got further, or the same
        {
            Debug.Log($"Conflict: this phone wins ({here} earned vs {there} in the cloud)");
            await SendAsync();
        }
    }

    async Task SendAsync()
    {
        var data = new Dictionary<string, object> { { CloudKey, ToData(false) } };
        await UgsCloud.Instance.Data.Player.SaveAsync(data);
        dirty = false;
        WriteLocal();
        Debug.Log("Cloud save pushed");
    }

    void TakeCloud(SaveData cloud)
    {
        FromData(cloud);
        dirty = false;
        WriteLocal();
    }

    static int Earned(SaveData d)
    {
        foreach (var e in d.entries) if (e.key == EarnedKey) return e.value;
        return 0;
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
