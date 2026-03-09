using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : NetworkBehaviour
{
    // Internal variables representing movement, rotation, and jump speed
    [SerializeField] private float movementSpeed = 7f;
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private float jumpSpeed = 10f;
    [SerializeField] private GameObject playerPrefab;

    // Checking player's position relative to the ground
    [SerializeField] private Transform groundCheck;

    // Internal variable for determining if the player is on the ground in order to jump
    [SerializeField] private float groundCheckDistance = 0.2f;

    private bool isGrounded;

    // Third person camera
    [SerializeField] private Transform cameraTransform;

    // Spawn area variable
    private BoxCollider spawnArea;
    
    // Rigidbody for physics
    [SerializeField] private Rigidbody rb;

    // Initializing movement vector to 0
    private Vector3 movementDirection = Vector3.zero;

    // Upon initializing, get rigid body component
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // On network spawn, spawn the players in the designated spawn area
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            cameraTransform = Camera.main.transform;
        }

        if (!IsServer) return;

        Debug.Log("Spawned player for client: " + OwnerClientId);

        // Getting and setting the spawn area for spawning players
        GameObject spawnObj = GameObject.Find("SpawnArea");
        spawnArea = spawnObj.GetComponent<BoxCollider>();

        Bounds bounds = spawnArea.bounds;

        float x = Random.Range(bounds.min.x, bounds.max.x);
        float z = Random.Range(bounds.min.z, bounds.max.z);

        float y = bounds.max.y + 0.5f;

        transform.position = new Vector3(x, y, z);
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);


        rb.isKinematic = !IsOwner;
    }

    // Getting movement
    void Update()
    {
        if (!IsOwner) return;
        
        //Getting input values as floats
        float _xPos = Input.GetAxis("Horizontal");
        float _yPos = Input.GetAxis("Vertical");

        //Input for jumping
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpSpeed);
        }

        //Creating movement direction vector based on camera position
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        movementDirection = forward * _yPos + right * _xPos;
        movementDirection.Normalize();
    }

    //Runs every physics iteration
    void FixedUpdate()
    {
        if (!IsOwner) return;

        isGrounded = Physics.Raycast(groundCheck.position, Vector3.down, groundCheckDistance);

        rb.MovePosition(rb.position + movementDirection * movementSpeed * Time.fixedDeltaTime);

        if (movementDirection != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(movementDirection, Vector3.up);

            rb.MoveRotation(
                Quaternion.RotateTowards(
                    rb.rotation,
                    toRotation,
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }
    }
}
