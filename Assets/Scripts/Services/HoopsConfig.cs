using System;
using UnityEngine;

// HoopsConfig.cs: every gameplay number of the Hoops mini-game in one asset.
[CreateAssetMenu(menuName = "Game/Hoops Config")]
public class HoopsConfig : ScriptableObject
{
    [Header("Every level")]
    public int shotsPerLevel = 6;
    public float levelSeconds = 60f;
    [Range(0f, 1f)] public float twoStarTimeLeft = 1f / 3f;    // share of the level time still left at the target: 2 stars (20 of 60 s)
    [Range(0f, 1f)] public float threeStarTimeLeft = 2f / 3f;  // ... 3 stars (40 of 60 s); a share, so it follows level_seconds

    [Header("Hoop movement, same pattern in every level")]
    public float moveVerticalAt = 15f;      // seconds into the level
    public float moveHorizontalAt = 30f;
    public float moveBothAt = 45f;
    public float horizontalRange = 1.5f;    // world units from the center
    public float verticalRange = 0.8f;

    [Header("Levels")]
    public HoopsLevel[] levels =
    {
        new HoopsLevel { targetHits = 3, hoopSpeed = 0.5f },
        new HoopsLevel { targetHits = 4, hoopSpeed = 0.8f },
        new HoopsLevel { targetHits = 5, hoopSpeed = 1.1f },
    };

    [Header("Throw")]
    public float startRadius = 1.5f;        // a swipe must start this close to the ball
    public float minSwipe = 0.5f;           // shorter swipes are ignored
    public float powerPerUnit = 1.5f;       // how far the ball goes per unit of swipe up
    public float aimPerUnit = 1.5f;         // how far sideways per unit of swipe sideways
    public float flightSeconds = 0.9f;
    public float arcHeight = 2f;            // how high above the landing point the arc goes
    public float farScale = 0.6f;           // ball size at the hoop
    public float hitToleranceX = 0.55f;     // how close to the rim center counts as a hit
    public float hitToleranceY = 0.6f;
    public float bankToleranceX = 0.45f;    // off the board: how close to the rim center still drops in

    [Header("Rubber ball")]
    public SurfaceMaterial boardMaterial;   // Assets/Config/Board
    public SurfaceMaterial rimMaterial;     // Assets/Config/Rim
    public SurfaceMaterial floorMaterial;   // Assets/Config/Grass
    public float rimZoneX = 1.0f;           // a miss this close to the rim center hits the rim and bounces off
    public float boardPop = 0.3f;           // how much of the ball's speed the board throws back up, times its bounciness
    public float floorY = -5.6f;            // world height of the floor the ball lands on (the ball's own row)
    public float floorFallSeconds = 0.5f;   // time to fall from rim height to the floor, from rest (sets gravity)
    public int floorBounces = 2;            // at most this many bounces; tiny ones stop early
    public float squash = 0.25f;            // how much the ball flattens when it hits the floor
    public float squashSeconds = 0.06f;

    // 0 = lost (target not reached), else 1-3 stars by how much time was left when the target was reached
    public int Stars(int level, int hits, int secondsLeft)
    {
        if (hits < levels[level].targetHits) return 0;
        if (secondsLeft >= Mathf.RoundToInt(threeStarTimeLeft * levelSeconds)) return 3;   // whole seconds, like the clock
        if (secondsLeft >= Mathf.RoundToInt(twoStarTimeLeft * levelSeconds)) return 2;
        return 1;
    }
}

[Serializable]
public class HoopsLevel
{
    public int targetHits;
    public float hoopSpeed;                 // world units per second
}