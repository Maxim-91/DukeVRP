using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private Transform orientation;
    [SerializeField] private float groundDrag;
    [SerializeField] private float playerHeight;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] private float jumpForce;
    [SerializeField] private float airMultiplier;
    [SerializeField] private float jumpCoolDown;
    private Rigidbody rBody;
    private float horizontalInput;
    private float verticalInput;
    private Vector3 movementDirection;
    private bool grounded;
    private Transform trans;
    private bool canJump;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rBody = GetComponent<Rigidbody>();
        trans = GetComponent<Transform>();
        rBody.maxLinearVelocity = movementSpeed;
        rBody.freezeRotation = true;
        canJump = true;
    }

    // Update is called once per frame
    void Update()
    {
        grounded = Physics.Raycast(trans.position, Vector3.down, playerHeight * 0.5f + 0.2f, groundLayer);

        ReadInputs();

        if (grounded) rBody.linearDamping = groundDrag;
        else rBody.linearDamping = 0;

        if (Input.GetKey(KeyCode.Space) && grounded && canJump)
        {
            canJump = false;

            Jump();

            Invoke("ResetCanJump", jumpCoolDown);
        }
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

        if(grounded) rBody.AddForce(movementDirection.normalized * movementSpeed * 10f, ForceMode.Force);
        if(!grounded) rBody.AddForce(movementDirection.normalized * movementSpeed * 10f * airMultiplier, ForceMode.Force);
    }

    private void Jump()
    {
        rBody.linearVelocity = new Vector3(rBody.linearVelocity.x, 0f, rBody.linearVelocity.z);
        rBody.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void ResetCanJump()
    { 
        canJump = true;
    }
}
