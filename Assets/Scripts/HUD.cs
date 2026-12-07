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
    public Text abilityText;
    public float abilityTextTime = 4f;

    PlayerStats stats;
    PlayerController player;
    float hideTextAt;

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

    public void ShowAbility(string ability)
    {
        if (ability == "doubleJump") abilityText.text = "Double Jump unlocked!\nPress Space again in the air";
        if (ability == "airDash") abilityText.text = "Air Dash unlocked!\nPress Left Shift";
        if (ability == "windSlash") abilityText.text = "Wind Slash unlocked!\nPress L";
        if (ability == "glide") abilityText.text = "Glide unlocked!\nHold Space while falling";
        if (ability == "wingBeat") abilityText.text = "Wing Beat unlocked!\nPress W + Space in the air";
        if (ability == "crown") abilityText.text = "Your wings are complete!";
        hideTextAt = Time.time + abilityTextTime;
    }

    void Update()
    {
        if (Time.time >= hideTextAt) abilityText.text = "";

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
