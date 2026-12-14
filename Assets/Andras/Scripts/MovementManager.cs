using UnityEngine;
using UnityEngine.InputSystem;

public class MovementManager : MonoBehaviour
{
    private bool isWalking;
    public bool thisSceneWalk;
    public SwimmingMovement swimmingMovement;
    public WalkingMovement walkingMovement;
    public GameObject dataSaver;
    public DataSaver ds; 

    private Rigidbody2D player;

    [SerializeField]private Vector2 offset;
    [SerializeField]private Vector2 boxSize;
    [SerializeField]private LayerMask boxLayer;

    public float waterJumpHeight;
    public float waterGravity;
    public float waterSpeed = 4f;

    private void Awake()
    {
        swimmingMovement = GetComponent<SwimmingMovement>();
        walkingMovement = GetComponent<WalkingMovement>();
        player = GetComponent<Rigidbody2D>();
        dataSaver = GameObject.Find("DataSaver");
        ds = dataSaver.GetComponent<DataSaver>();
    }

    private void Start()
    {
        if (thisSceneWalk)
        {
            SwitchToWalking();
        }
        if ()
        player.transform.position = ds.savedPosition;
    }

    private void Update()
    {
        if (!isWalking && walkingMovement.IsGrounded())
        {
            SwitchToWalking();
        }
    }

    private bool CantStartSwimming()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position + (Vector3)offset, boxSize, 0, Vector2.zero, 0, boxLayer);

        return hit;
    }

    public void SwitchToWalking()
    {
        if (!thisSceneWalk)
        {
            player.gravityScale = waterGravity;
            walkingMovement.jumpHeight = waterJumpHeight;
            walkingMovement.speed = waterSpeed;
        } else
        {
            player.gravityScale = 5;
        }
        player.freezeRotation = true;
        swimmingMovement.enabled = false;
        walkingMovement.enabled = true;
        isWalking = true;
        walkingMovement.movement = 0;
    }

    public void SwitchToSwimming(InputAction.CallbackContext ctx)
    {
        if (walkingMovement.IsGrounded() || CantStartSwimming() || ctx.canceled)
            return;

        if (!thisSceneWalk)
        {
            player.gravityScale = 0;
            player.freezeRotation = false;
            isWalking = false; 
            walkingMovement.enabled = false;
            swimmingMovement.enabled = true;
            swimmingMovement.smoothMovement = Vector2.zero;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + (Vector3)offset, boxSize);
    }
}
