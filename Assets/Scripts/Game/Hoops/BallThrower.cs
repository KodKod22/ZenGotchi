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

    void OnDisable() => swipeStart = null;      // paused in the middle of a swipe: forget it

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
        float gravity = Gravity();
        bool swish = false;   // the ball went down through the rim during the arc
        Vector3 prev = start;

        // 1 · the arc: up, then down onto the landing point, getting smaller
        for (float t = 0f; t < 1f; t += Time.deltaTime / Hoops.flightSeconds)
        {
            Vector3 p = Vector3.Lerp(start, landing, t);
            p.y += Hoops.arcHeight * 4f * t * (1f - t);
            transform.position = p;
            transform.localScale = Vector3.one * Mathf.Lerp(1f, Hoops.farScale, t);
            if (t > 0.5f)
            {
                ballSprite.sortingOrder = behindRimOrder;   // past the top: behind the rim
                if (CrossesRim(prev, p)) swish = true;
            }
            prev = p;
            yield return null;
        }
        transform.position = landing;
        // speed at the end of the arc (the arc's slope at t = 1), so the fall goes on from it without a stop
        Vector3 velocity = (landing - start + Vector3.down * 4f * Hoops.arcHeight) / Hoops.flightSeconds;

        // 2 · hit or miss. A basket only counts when the ball comes down through the rim from above:
        // a throw too weak to get up to the rim never counts.
        Vector3 d = landing - rim.position;
        bool hit = swish;

        // 2a · at or above the rim: does it fall straight down through it?
        if (!hit && d.y >= 0f && Mathf.Abs(XAtRimHeight(landing, velocity, gravity) - rim.position.x) <= Hoops.hitToleranceX)
            hit = true;

        // 2b · above the rim, on the board: it hits the board, loses speed, pops up a little and falls.
        //      A bank shot counts if that fall goes through the rim.
        else if (!hit && d.y >= 0f && OnBoard(landing))
        {
            SurfaceMaterial board = Hoops.boardMaterial;
            float pop = velocity.magnitude * (board != null ? board.bounciness : 0.5f) * Hoops.boardPop;
            // the board faces the player, so the hit only slows the ball along it (friction), plus a small pop up
            velocity = SurfaceMaterial.Bounce(board, velocity, Vector3.back) + Vector3.up * pop;
            hit = Mathf.Abs(XAtRimHeight(landing, velocity, gravity) - rim.position.x) <= Hoops.bankToleranceX;
        }

        // 2c · a miss close to the rim: it hits the rim and bounces off, up and away from the center
        else if (!hit && Mathf.Abs(d.x) <= Hoops.rimZoneX && Mathf.Abs(d.y) <= Hoops.hitToleranceY)
        {
            ballSprite.sortingOrder = frontOrder;
            float side = d.x != 0f ? Mathf.Sign(d.x) : (UnityEngine.Random.value < 0.5f ? -1f : 1f);
            velocity = SurfaceMaterial.Bounce(Hoops.rimMaterial, velocity, new Vector3(side * 0.3f, 1f, 0f));
        }

        // a hit drops straight through the net, which slows it down
        if (hit) velocity = new Vector3(0f, Mathf.Min(velocity.y, 0f) * 0.5f, 0f);

        // 3 · fall to the floor (through the net, or past it), then bounce on the grass
        yield return FallAndBounce(velocity, gravity);

        // 4 · back to the start
        transform.position = start;
        transform.localScale = Vector3.one;
        ballSprite.sortingOrder = frontOrder;
        Landed?.Invoke(hit);
    }

    // Gravity that takes the ball from rim height to the floor in floorFallSeconds, from rest.
    float Gravity()
    {
        float drop = Mathf.Max(0.1f, rim.position.y - Hoops.floorY);
        return 2f * drop / (Hoops.floorFallSeconds * Hoops.floorFallSeconds);
    }

    // Did the ball go down through the rim between these two points?
    bool CrossesRim(Vector3 from, Vector3 to)
    {
        float y = rim.position.y;
        if (!(from.y > y && to.y <= y)) return false;
        float x = Mathf.Lerp(from.x, to.x, (from.y - y) / (from.y - to.y));
        return Mathf.Abs(x - rim.position.x) <= Hoops.hitToleranceX;
    }

    // Where the ball will be sideways when it comes down to rim height from this point and speed.
    float XAtRimHeight(Vector3 from, Vector3 velocity, float gravity)
    {
        float drop = Mathf.Max(0f, from.y - rim.position.y);
        // solve: drop = -vy*t + g*t*t/2 for the first t after now (works for a ball going up too)
        float vy = velocity.y;
        float time = (vy + Mathf.Sqrt(vy * vy + 2f * gravity * drop)) / gravity;
        return from.x + velocity.x * time;
    }

    // Falls to the floor from its current speed, growing back to full size on the way (bouncing
    // back towards the player), then bounces on the floor material until the bounces get tiny.
    IEnumerator FallAndBounce(Vector3 velocity, float gravity)
    {
        float floorY = Hoops.floorY;
        yield return Move(velocity, gravity, floorY, true);

        velocity = lastVelocity;
        for (int i = 0; i < Hoops.floorBounces; i++)
        {
            yield return Squash();
            velocity = SurfaceMaterial.Bounce(Hoops.floorMaterial, velocity, Vector3.up);
            if (velocity.y * velocity.y / (2f * gravity) < 0.05f) break;   // lower than this: stop bouncing
            yield return Move(velocity, gravity, floorY, false);
            velocity = lastVelocity;
        }
    }

    Vector3 lastVelocity;   // the ball's speed when Move reached the floor

    // Moves the ball with gravity until it comes down to the floor. growBack: scale up to full size on the way down.
    IEnumerator Move(Vector3 velocity, float gravity, float floorY, bool growBack)
    {
        Vector3 p = transform.position;
        float fromY = p.y;
        float fromScale = transform.localScale.x;
        for (float time = 0f; time < 3f; time += Time.deltaTime)   // 3 s: a safety stop
        {
            yield return null;
            velocity.y -= gravity * Time.deltaTime;
            p += velocity * Time.deltaTime;
            if (p.y <= floorY && velocity.y < 0f) break;
            transform.position = p;
            if (growBack && fromY > floorY)
                transform.localScale = Vector3.one * Mathf.Lerp(fromScale, 1f, (fromY - p.y) / (fromY - floorY));
        }
        transform.position = new Vector3(p.x, floorY, 0f);
        if (growBack) transform.localScale = Vector3.one;
        lastVelocity = velocity;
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
