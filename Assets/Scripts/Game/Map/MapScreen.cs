using UnityEngine;

// MapScreen.cs: fills the level nodes on the Map from the save.
public class MapScreen : MonoBehaviour
{
    [SerializeField] LevelNode[] nodes;      // level 1 first (bottom of the path)

    void Start()
    {
        int unlocked = HoopsProgress.Unlocked;
        for (int i = 0; i < nodes.Length; i++)
            nodes[i].Setup(i, i <= unlocked, i == unlocked, HoopsProgress.BestStars(i));
    }
}
