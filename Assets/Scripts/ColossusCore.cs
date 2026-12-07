using UnityEngine;

public class ColossusCore : MonoBehaviour
{
    public SpriteRenderer[] brokenPictures;

    bool broken;

    void OnEnable()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null) return;
        foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), his);
        }
    }

    public void TakeHit()
    {
        GildedColossus colossus = GetComponentInParent<GildedColossus>();
        if (broken || !colossus.armDown.activeSelf) return;

        broken = true;
        foreach (SpriteRenderer picture in brokenPictures)
        {
            picture.enabled = true;
        }
        colossus.CoreBroken();
    }
}
