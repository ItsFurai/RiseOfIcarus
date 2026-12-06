using UnityEngine;
using UnityEngine.UI;

// On the HUD prefab. Finds Icarus by itself, so there is nothing to connect in the level.
public class HUD : MonoBehaviour
{
    public Image[] hearts;           // 5 hearts, left to right
    public Sprite heartFull;
    public Sprite heartEmpty;
    public Image wingTracker;
    public Sprite[] trackerSprites;  // wing_tracker_0 to wing_tracker_6
    public GameObject heatGroup;     // only shown in levels where Icarus has PlayerHeat
    public Image heatFill;
    public GameObject heatWarning;

    PlayerStats stats;
    PlayerController player;

    void Start()
    {
        stats = FindObjectOfType<PlayerStats>();
        player = FindObjectOfType<PlayerController>();

        // PlayerHeat moves the bar itself, it just needs to know which one
        PlayerHeat heat = FindObjectOfType<PlayerHeat>();
        heatGroup.SetActive(heat != null);
        if (heat != null)
        {
            heat.heatBarFill = heatFill;
            heat.heatWarning = heatWarning;
        }
    }

    void Update()
    {
        // hearts (all empty when Icarus is gone)
        int health = 0;
        if (stats != null) health = stats.health;
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < health) hearts[i].sprite = heartFull;
            else hearts[i].sprite = heartEmpty;
        }

        // wing pieces: one for each unlocked move, plus the crown piece
        if (player == null) return;
        int pieces = 0;
        if (player.hasDoubleJump) pieces++;
        if (player.hasAirDash) pieces++;
        if (player.hasWindSlash) pieces++;
        if (player.hasGlide) pieces++;
        if (player.hasWingBeat) pieces++;
        if (player.hasCrownPiece) pieces++;
        wingTracker.sprite = trackerSprites[pieces];
    }
}
