using UnityEngine;
using UnityEngine.UI;

// Put this on Icarus (Levels 5 and 6 only).
// Follows the GDD Heat flowchart:
//   in sunlight -> heat rises, in shade -> heat falls
//   80% or more -> sizzle sound, warning icon, Icarus glows red
//   100%        -> wings off for 3 seconds, lose 1 health, heat back to 50%
public class PlayerHeat : MonoBehaviour
{
    public float heat = 0f;             // 0 to 100
    public float coolInShade = 25f;     // per second behind a pillar
    public float coolOutside = 10f;     // per second when not in any sunlight zone
    public Image heatBarFill;           // heat_bar_fill (Image Type: Filled, Horizontal)
    public GameObject heatWarning;      // heat_warning icon, starts switched off
    public AudioSource sizzleSound;     // AudioSource with sfx_heat_sizzle

    public bool wingsOff = false;       // check this before double jump, dash, glide and wing beat
    float wingsOffUntil;

    float sunRate;      // how fast the sunlight Icarus is standing in heats him
    bool inShade;
    bool warned;
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        // forget last step's zones; OnTriggerStay2D fills them in again
        sunRate = 0f;
        inShade = false;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        HeatZone zone = other.GetComponent<HeatZone>();
        if (zone == null) return;
        if (zone.isShade) inShade = true;
        else if (zone.heatPerSecond > sunRate) sunRate = zone.heatPerSecond;
    }

    void Update()
    {
        // 1. rise in sunlight, fall in shade
        if (inShade) heat -= coolInShade * Time.deltaTime;
        else if (sunRate > 0) heat += sunRate * Time.deltaTime;
        else heat -= coolOutside * Time.deltaTime;
        heat = Mathf.Clamp(heat, 0f, 100f);

        // 2. warning at 80%
        bool hot = heat >= 80f;
        if (hot && !warned && sizzleSound != null) sizzleSound.Play();
        warned = hot;
        if (heatWarning != null) heatWarning.SetActive(hot);
        if (hot) sr.color = new Color(1f, 0.6f, 0.5f);
        else sr.color = Color.white;

        // 3. overheated at 100%
        if (heat >= 100f)
        {
            wingsOff = true;
            wingsOffUntil = Time.time + 3f;
            GetComponent<PlayerStats>().TakeDamage(1);
            heat = 50f;
        }
        if (wingsOff && Time.time >= wingsOffUntil)
        {
            wingsOff = false;
        }

        // 4. show it on the HUD
        if (heatBarFill != null) heatBarFill.fillAmount = heat / 100f;
    }
}
