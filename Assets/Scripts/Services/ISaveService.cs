using System;
using System.Threading.Tasks;

public interface ISaveService
{
    int GetInt(string key, int fallback = 0);
    void SetInt(string key, int value);
    void SaveNow();     // on the way out: write the local save, no network
    Task LoadAsync();   // at startup: cloud if reachable, else local
    Task PushAsync();   // at checkpoints: send to the cloud if dirty
    Task ReplaceWithCloudAsync(); // after switching player: drop local, take the cloud
    event Action Changed;         // the whole save was replaced: redraw what you show
}
