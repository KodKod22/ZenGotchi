using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ButtonHaptics.cs: a tiny tick on every button, in every scene, without adding a script to each one.
// Bootstrap adds it to its own object (DontDestroyOnLoad).
public class ButtonHaptics : MonoBehaviour
{
    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (var root in scene.GetRootGameObjects())
            foreach (var button in root.GetComponentsInChildren<Button>(true))   // true: closed panels too
                button.onClick.AddListener(Tick);
    }

    static void Tick() => Services.Haptics.Play(Haptic.Tap);
}
