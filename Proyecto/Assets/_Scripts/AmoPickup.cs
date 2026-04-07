using UnityEngine;

public class AmoPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerShoot playerShoot = collision.GetComponent<PlayerShoot>();
        if (playerShoot != null && playerShoot.NeedsAmmo())
        {
            playerShoot.Reload();
            Destroy(gameObject);
        }
    }
}
