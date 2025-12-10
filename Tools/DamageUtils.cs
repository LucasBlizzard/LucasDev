using UnityEngine;

public static class DamageUtils
{
    /// <summary>
    /// Deals AOE damage to all IDamageable objects within a circle.
    /// </summary>
    /// <param name="position">Center of the AOE.</param>
    /// <param name="radius">Radius of the AOE.</param>
    /// <param name="damage">Amount of damage to apply.</param>
    /// <param name="layerMask">Layer mask to filter targets.</param>
    public static void DealAOEDamage(Vector3 position, float radius, int damage, LayerMask layerMask)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, radius, layerMask);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<IDamageable>(out var target))
            {
                target.TakeDamage(damage);
            }
        }
    }
}
