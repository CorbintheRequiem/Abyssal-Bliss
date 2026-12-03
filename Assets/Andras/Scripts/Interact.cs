using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    private Camera camera;

    [SerializeField] private GameObject interactionArea;
    private GameObject interactCollision;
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

        if (interactCollision.layer == LayerMask.NameToLayer("Interactable") && interactCollision.TryGetComponent(out Interactable interactable))
        {
            interactable.onInteract.Invoke();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Interactable interactable))
        {
            interactCollision = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Interactable interactable))
        {
            interactCollision = null;
        }
    }
}
