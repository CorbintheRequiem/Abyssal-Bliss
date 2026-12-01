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
        RaycastHit2D hit = Physics2D.CircleCast(transform.position + (Vector3)swimming.movement, Vector2.zero, 0, attackLayer);

        if (hit)
        {
            Debug.Log(hit.collider.gameObject.name);
            Destroy(hit.collider.gameObject, 0);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position + (Vector3)swimming.mo, attackRadius);
    }
}
