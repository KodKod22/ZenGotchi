using System.Threading.Tasks;

public interface ISaveService
{
    int GetInt(string key, int fallback = 0);
    void SetInt(string key, int value);
    Task LoadAsync();   // at startup: cloud if reachable, else local
    Task PushAsync();   // at checkpoints: send to the cloud if dirty
}
