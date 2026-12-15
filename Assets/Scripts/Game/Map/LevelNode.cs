using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// LevelNode.cs: one level on the Map: its number, best stars, open or locked. MapScreen calls Setup.
public class LevelNode : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image background;
    [SerializeField] TMP_Text number;
    [SerializeField] Image[] stars;          // three small stars under the node
    [SerializeField] Sprite starOn, starOff;
    [SerializeField] GameObject lockIcon;
    [SerializeField] GameObject petMarker;   // the egg: "you are here"
    [SerializeField] Color openColor, lockedColor;

    int level;

    public void Setup(int levelIndex, bool open, bool current, int bestStars)
    {
        level = levelIndex;
        number.text = (levelIndex + 1).ToString();
        number.gameObject.SetActive(open);
        lockIcon.SetActive(!open);
        background.color = open ? openColor : lockedColor;
        button.interactable = open;
        petMarker.SetActive(current);
        transform.localScale = Vector3.one * (current ? 1.15f : 1f);   // the next level stands out
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].gameObject.SetActive(open);
            stars[i].sprite = i < bestStars ? starOn : starOff;
        }
        button.onClick.AddListener(Play);
    }

    void Play()
    {
        HoopsProgress.Selected = level;
        SceneManager.LoadScene("Hoops");
    }
}
