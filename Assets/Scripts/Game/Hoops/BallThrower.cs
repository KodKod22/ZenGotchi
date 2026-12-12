using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// BallThrower.cs: swipe up from the ball to throw it. Fake depth: the ball shrinks as it flies.
// On the Ball. The level manager sets CanThrow and listens to Thrown and Landed.
public class BallThrower : MonoBehaviour
{
    [SerializeField] Transform rim;             // drag Hoop/Rim here
    [SerializeField] SpriteRenderer ballSprite; // drag the Ball's SpriteRenderer here
    [SerializeField] SpriteRenderer backboard;  // drag Hoop/Backboard here
    [SerializeField] int behindRimOrder = 5;    // sorting order while falling through the net

    public bool CanThrow { get; set; }
    public event Action Thrown;                 // a shot was used
    public event Action<bool> Landed;           // true = hit

    Vector3 start;
    int frontOrder;
    Vector3? swipeStart;
    Camera cam;

    HoopsConfig Hoops => Services.Config.Hoops;

    void Awake()
    {
        cam = Camera.main;
        start = transform.position;
        frontOrder = ballSprite.sortingOrder;
    }

    void Update()
    {
        var pointer = Pointer.current;
        if (!CanThrow || pointer == null) return;

        Vector3 world = cam.ScreenToWorldPoint(pointer.position.ReadValue());
        world.z = 0f;

        if (pointer.press.wasPressedThisFrame &&
            Vector2.Distance(world, start) <= Hoops.startRadius)
            swipeStart = world;

        if (pointer.press.wasReleasedThisFrame && swipeStart.HasValue)
        {
            Vector3 swipe = world - swipeStart.Value;
            swipeStart = null;
            if (swipe.y >= Hoops.minSwipe) StartCoroutine(Fly(swipe));
        }
    }

    IEnumerator Fly(Vector3 swipe)
    {
        CanThrow = false;
        Thrown?.Invoke();

        Vector3 landing = start + new Vector3(swipe.x * Hoops.aimPerUnit, swipe.y * Hoops.powerPerUnit, 0f);

        // 1 · the arc: up, then down onto the landing point, getting smaller
        for (float t = 0f; t < 1f; t += Time.deltaTime / Hoops.flightSeconds)
        {
            Vector3 p = Vector3.Lerp(start, landing, t);
            p.y += Hoops.arcHeight * 4f * t * (1f - t);
            transform.position = p;
            transform.localScale = Vector3.one * Mathf.Lerp(1f, Hoops.farScale, t);
            if (t > 0.5f) ballSprite.sortingOrder = behindRimOrder;   // past the top: behind the rim
            yield return null;
        }
        transform.position = landing;

        // 2 · hit or miss, against where the rim is right now
        Vector3 d = landing - rim.position;
        bool hit = Mathf.Abs(d.x) <= Hoops.hitToleranceX && Mathf.Abs(d.y) <= Hoops.hitToleranceY;

        // 2b · too high but on the board: it bounces off and slides down to the rim
        if (!hit && d.y > Hoops.hitToleranceY && OnBoard(landing))
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / Hoops.bankSeconds)
            {
                transform.position = Vector3.Lerp(landing, new Vector3(landing.x, rim.position.y, 0f), t);
                yield return null;
            }
            transform.position = new Vector3(landing.x, rim.position.y, 0f);
            d = transform.position - rim.position;
            hit = Mathf.Abs(d.x) <= Hoops.bankToleranceX;
        }

        // 2c · a miss close to the rim: it hits the rim and hops off, in front of it
        d = transform.position - rim.position;
        if (!hit && Mathf.Abs(d.x) <= Hoops.rimZoneX && Mathf.Abs(d.y) <= Hoops.hitToleranceY)
        {
            ballSprite.sortingOrder = frontOrder;
            float side = d.x != 0f ? Mathf.Sign(d.x) : (UnityEngine.Random.value < 0.5f ? -1f : 1f);
            Vector3 hopFrom = transform.position;
            Vector3 hopTo = hopFrom + new Vector3(side * Hoops.rimBounceSideways, 0f, 0f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / Hoops.rimBounceSeconds)
            {
                Vector3 p = Vector3.Lerp(hopFrom, hopTo, t);
                p.y += Hoops.rimBounceHeight * 4f * t * (1f - t);
                transform.position = p;
                yield return null;
            }
            transform.position = hopTo;
        }

        // 3 · fall to the floor (through the net, or past it), then bounce like rubber
        yield return FallAndBounce();

        // 4 · back to the start
        transform.position = start;
        transform.localScale = Vector3.one;
        ballSprite.sortingOrder = frontOrder;
        Landed?.Invoke(hit);
    }

    // Falls to the floor, speeding up, then bounces a few times, each bounce lower.
    IEnumerator FallAndBounce()
    {
        Vector3 from = transform.position;
        float floorY = from.y - Hoops.floorDrop;

        for (float t = 0f; t < 1f; t += Time.deltaTime / Hoops.fallSeconds)
        {
            transform.position = new Vector3(from.x, from.y - Hoops.floorDrop * t * t, 0f);
            yield return null;
        }
        transform.position = new Vector3(from.x, floorY, 0f);

        float height = Hoops.firstBounceHeight;
        for (int i = 0; i < Hoops.floorBounces; i++)
        {
            yield return Squash();
            // the higher the bounce, the longer it takes (like real gravity)
            float seconds = 2f * Hoops.fallSeconds * Mathf.Sqrt(height / Hoops.floorDrop);
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                transform.position = new Vector3(from.x, floorY + height * 4f * t * (1f - t), 0f);
                yield return null;
            }
            transform.position = new Vector3(from.x, floorY, 0f);
            height *= Hoops.bounciness;
        }
        yield return Squash();
    }

    // Flattens the ball for a moment when it hits the floor.
    IEnumerator Squash()
    {
        Vector3 normal = transform.localScale;
        transform.localScale = new Vector3(normal.x * (1f + Hoops.squash), normal.y * (1f - Hoops.squash), normal.z);
        yield return new WaitForSeconds(Hoops.squashSeconds);
        transform.localScale = normal;
    }

    // Is this point on the backboard?
    bool OnBoard(Vector3 p)
    {
        Bounds b = backboard.bounds;
        return p.x >= b.min.x && p.x <= b.max.x && p.y >= b.min.y && p.y <= b.max.y;
    }
}
