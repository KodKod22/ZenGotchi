// PlayerIdLabel.cs: on the Settings panel, shows who the player is
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class PlayerIdLabel : MonoBehaviour
{
    // Every time Settings opens: the ID can change after signing in with an account
    void OnEnable() => Refresh();

    public void Refresh() => GetComponent<TMP_Text>().text = $"Player ID: {Ugs.PlayerId}";
}
