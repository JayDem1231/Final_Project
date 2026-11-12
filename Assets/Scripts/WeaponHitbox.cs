using System.Collections.Generic;
using UnityEngine;

public class WeaponHitbox : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private LayerMask damageableLayer;

    private Collider weaponCollider;
    private bool isCollidingActive = false;
    private HashSet<IDamageable> alreadyHitTargets = new HashSet<IDamageable>();

    private void Awake()
    {
        weaponCollider = GetComponent<Collider>();
        SetHitboxActive(false);
    }

    public void EnableHitbox()
    {
        alreadyHitTargets.Clear();
        isCollidingActive = true;
        if (weaponCollider != null) weaponCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        isCollidingActive = false;
        if (weaponCollider != null) weaponCollider.enabled = false;
        alreadyHitTargets.Clear();
    }

    private void SetHitboxActive(bool active)
    {
        isCollidingActive = active;
        if (weaponCollider != null) weaponCollider.enabled = active;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isCollidingActive) return;

        if ((damageableLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            if (other.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                if (!alreadyHitTargets.Contains(damageable))
                {
                    alreadyHitTargets.Add(damageable);
                    Vector3 hitPoint = other.ClosestPoint(transform.position);
                    damageable.TakeDamage(damage, hitPoint);
                    Debug.Log("Hit registered on parent of: " + other.gameObject.name);
                }
            }
        }
    }
}
