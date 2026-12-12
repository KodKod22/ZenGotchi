using UnityEngine;

// SurfaceMaterial.cs: how a surface treats the ball when it hits it, like a PhysicsMaterial2D
// for the Hoops throw (which is animated in code, not moved by Unity physics).
[CreateAssetMenu(menuName = "Game/Surface Material")]
public class SurfaceMaterial : ScriptableObject
{
    [Range(0f, 1f)] public float bounciness = 0.5f;  // how much of the speed into the surface comes back out
    [Range(0f, 1f)] public float friction = 0.3f;    // how much of the speed along the surface is lost

    // The ball's speed after it hits a surface facing this way (normal).
    // A missing material bounces like a middle-of-the-road surface.
    public static Vector3 Bounce(SurfaceMaterial m, Vector3 velocity, Vector3 normal)
    {
        float bounciness = m != null ? m.bounciness : 0.5f;
        float friction = m != null ? m.friction : 0.3f;
        normal = normal.normalized;
        Vector3 into = Vector3.Dot(velocity, normal) * normal;   // the part going into the surface
        Vector3 along = velocity - into;                         // the part sliding along it
        return -into * bounciness + along * (1f - friction);
    }
}
