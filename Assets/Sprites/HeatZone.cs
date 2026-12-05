using UnityEngine;

// Put this on an empty object with a BoxCollider2D set to Is Trigger.
// Sunlight: isShade off, heatPerSecond = how fast the bar fills there.
// Shade (behind a pillar): isShade on.
public class HeatZone : MonoBehaviour
{
    public bool isShade = false;
    public float heatPerSecond = 10f;   // slow 5, medium 10, fast 30
}
