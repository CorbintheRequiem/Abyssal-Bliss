using UnityEngine;
using UnityEngine.InputSystem;

public class Hitbox : MonoBehaviour
{
    public float attackRadius = 1.5f;
    public LayerMask attackLayer;

    private SwimmingMovement swimming;

    void Awake()
    {
        swimming = GetComponent<SwimmingMovement>();
    }

    public void Attack(InputAction.CallbackContext ctx)
    {
        RaycastHit2D hit = Physics2D.CircleCast(transform.position + (Vector3)swimming.movement, attackRadius, Vector2.zero, 0, attackLayer);

        Debug.Log(hit.collider.gameObject.name);

        if (hit)
        {
            Debug.Log(hit.collider.gameObject.name);

            if (hit.collider.TryGetComponent(out PlayerStats targetStats) && TryGetComponent(out PlayerStats playerstats))
            {
                float calculatedDamage = playerstats.damage - targetStats.defence;
                targetStats.currentHealth -= calculatedDamage;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position + (Vector3)swimming.movement, attackRadius);
    }
}
