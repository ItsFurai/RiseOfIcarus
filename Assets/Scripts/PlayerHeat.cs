using UnityEngine;
using UnityEngine.UI;

public class PlayerHeat : MonoBehaviour
{
    public float heat = 0f;
    public float coolInShade = 25f;
    public float coolOutside = 10f;
    public Image heatBarFill;
    public GameObject heatWarning;
    public AudioSource sizzleSound;

    public bool wingsOff = false;
    float wingsOffUntil;

    float sunRate;
    bool inShade;
    bool warned;
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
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
        if (inShade) heat -= coolInShade * Time.deltaTime;
        else if (sunRate > 0) heat += sunRate * Time.deltaTime;
        else heat -= coolOutside * Time.deltaTime;
        heat = Mathf.Clamp(heat, 0f, 100f);

        bool hot = heat >= 80f;
        if (hot && !warned && sizzleSound != null) sizzleSound.Play();
        warned = hot;
        if (heatWarning != null) heatWarning.SetActive(hot);
        if (hot) sr.color = new Color(1f, 0.6f, 0.5f);
        else sr.color = Color.white;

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

        if (heatBarFill != null) heatBarFill.fillAmount = heat / 100f;
    }
}
