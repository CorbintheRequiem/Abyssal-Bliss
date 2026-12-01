using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    public Vector2 boxSize;
    public LayerMask boxLayer;
    private Vector2 interactDirection;
    private float interactDistance;
    private Camera camera;
    private RaycastHit2D interactionArea;

    private void Start()
    {
        camera = Camera.main;
    }

    private void Update()
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector2 mousePosition = camera.ScreenToWorldPoint(mouse);
        Vector2 direction = (mousePosition - (Vector2)transform.position).normalized;
        //interactRay = Physics2D.Raycast(transform.position, interactDirection, interactDistance, boxLayer);

    }

    public void InteractWith(InputAction.CallbackContext ctx)
    {
        if (ctx.ReadValue<float>() == 0)
            return;

        //RaycastHit2D hit = Physics2D.BoxCast(transform.position, boxSize, 0, Vector2.zero, 0, boxLayer);
        RaycastHit2D hit = interactionArea;

        if (hit && hit.collider.TryGetComponent(out Interactable interactable))
        {
            interactable.onInteract.Invoke();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(transform.position, interactDirection.normalized * interactDistance);
    }
}
