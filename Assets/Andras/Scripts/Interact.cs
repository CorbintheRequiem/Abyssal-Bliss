using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    private Camera camera;

    private GameObject interactionArea;
    private Collider2D interactCollision;
    private Interactable interactable;

    private void Start()
    {
        camera = Camera.main;
    }

    private void Update()
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector2 mousePosition = camera.ScreenToWorldPoint(mouse);
        Vector2 direction = (mousePosition - (Vector2)transform.position).normalized;
        interactionArea.transform.up = -direction;
    }

    public void InteractWith(InputAction.CallbackContext ctx)
    {
        if (ctx.ReadValue<float>() == 0)
            return;

        if (interactCollision)
        {
            interactable.onInteract.Invoke();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Interactable interactable))
        {
            interactCollision = collision;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Interactable interactable))
        {
            interactCollision = null;
        }
    }

    private void OnDrawGizmos()
    {
        ;
    }
}
