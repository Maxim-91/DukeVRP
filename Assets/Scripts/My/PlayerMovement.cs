using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private Transform orientation;
    private Rigidbody rBody;
    private float horizontalInput;
    private float verticalInput;
    private Vector3 movementDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rBody = GetComponent<Rigidbody>();
        rBody.maxLinearVelocity = movementSpeed;
        rBody.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        ReadInputs();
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
