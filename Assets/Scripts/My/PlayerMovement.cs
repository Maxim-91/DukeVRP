using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private Transform orientation;
    [SerializeField] private float groundDrag;
    [SerializeField] private float playerHeight;
    [SerializeField] LayerMask groundLayer;
    private Rigidbody rBody;
    private float horizontalInput;
    private float verticalInput;
    private Vector3 movementDirection;
    private bool grounded;
    private Transform trans;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rBody = GetComponent<Rigidbody>();
        trans = GetComponent<Transform>();
        rBody.maxLinearVelocity = movementSpeed;
        rBody.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        grounded = Physics.Raycast(trans.position, Vector3.down, playerHeight * 0.5f + 0.2f, groundLayer);

        ReadInputs();

        if(grounded) rBody.linearDamping = groundDrag;
        else rBody.linearDamping = 0;
    }

    void FixedUpdate()
    {
        Move();
    }

    private void ReadInputs()
    {
        horizontalInput = Input.GetAxisRaw("KeyHorizontal");
        verticalInput = Input.GetAxisRaw("KeyVertical");
    }

    private void Move()
    {
        movementDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        rBody.AddForce(movementDirection.normalized * movementSpeed * 10f, ForceMode.Force);
    }
}
