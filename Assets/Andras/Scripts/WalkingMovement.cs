using UnityEngine;
using UnityEngine.InputSystem;

public class WalkingMovement : MonoBehaviour
{
    private Rigidbody2D rb2d;

    public float speed = 8f;
    private float currentSpeed;
    public float jumpHeight = 15f;

    public float movement;

    [SerializeField] private Vector2 offset;
    [SerializeField]  private Vector2 boxSize;
    [SerializeField]  private LayerMask boxLayer;

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb2d.linearVelocityX = movement * speed;
        if (transform.rotation != Quaternion.identity)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.identity, 270 * Time.deltaTime);
        }
    }

    public void Move(InputAction.CallbackContext ctx)
    {
        movement = ctx.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled || !IsGrounded())
            return;

            rb2d.linearVelocityY = jumpHeight;
    }

    public bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position + (Vector3)offset, boxSize, 0, Vector2.zero, 0, boxLayer);

        return hit;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + (Vector3)offset, boxSize);
    }
}
