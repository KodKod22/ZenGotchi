using TMPro;
using UnityEngine;

public class CoinCounter : MonoBehaviour
{
    [SerializeField] TMP_Text label;         // drag your coin text here

    void Start() => Show();

    // Signing in to an account replaces the whole save: show the new coins
    void OnEnable()  { if (Services.Save != null) Services.Save.Changed += Show; }
    void OnDisable() { if (Services.Save != null) Services.Save.Changed -= Show; }

    public void Add(int amount)              // a button: On Click () → CoinCounter.Add, 10
    {
        Services.Save.SetInt("coins", Services.Save.GetInt("coins") + amount);
        Show();
    }

    public void Show() => label.text = Services.Save.GetInt("coins").ToString();
}
