using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public Image[] hearts;
    public Sprite heartFull;
    public Sprite heartEmpty;
    public Image wingTracker;
    public Sprite[] trackerSprites;
    public GameObject heatGroup;
    public Image heatFill;
    public GameObject heatWarning;

    PlayerStats stats;
    PlayerController player;

    void Start()
    {
        stats = FindObjectOfType<PlayerStats>();
        player = FindObjectOfType<PlayerController>();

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
        int health = 0;
        if (stats != null) health = stats.health;
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < health) hearts[i].sprite = heartFull;
            else hearts[i].sprite = heartEmpty;
        }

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
