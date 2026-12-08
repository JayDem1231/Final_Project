using UnityEngine;

public class EnemyDamageHitbox : MonoBehaviour
{
    [SerializeField] private float damage = 15f;
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        // If you check tag, make sure the player root or hit collider is tagged "Player"
        if (!string.IsNullOrEmpty(playerTag) && !other.CompareTag(playerTag) && !other.transform.root.CompareTag(playerTag))
            return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}
