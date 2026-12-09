// AccountPanel.cs: on the Settings panel. Username + password, two buttons.
using TMPro;
using UnityEngine;

public class AccountPanel : MonoBehaviour
{
    [SerializeField] TMP_InputField username;
    [SerializeField] TMP_InputField password;   // Content Type: Password
    [SerializeField] TMP_Text status;
    [SerializeField] PlayerIdLabel idLabel;

    public async void SaveProgress()            // On Click () -> "Save my progress"
    {
        status.text = "Saving...";
        var error = await Ugs.AddAccountAsync(username.text, password.text);
        if (error != null) { status.text = error; return; }
        await Services.Save.PushAsync();
        status.text = "Saved. Sign in with it on any phone.";
    }

    public async void SignIn()                  // On Click () -> "I have an account"
    {
        status.text = "Signing in...";
        var error = await Ugs.SignInAccountAsync(username.text, password.text);
        if (error != null) { status.text = error; return; }
        await Services.Save.ReplaceWithCloudAsync();
        status.text = "Welcome back!";
        idLabel.Refresh();                      // the Player ID changed
    }
}
