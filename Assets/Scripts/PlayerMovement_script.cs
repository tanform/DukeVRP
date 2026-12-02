using UnityEngine;

public class PlayerMovement_script : MonoBehaviour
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
    }

    // Update is called once per frame
    void Update()
    {
        ReadInputs();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void ReadInputs()
    {
        horizontalInput = Input.GetAxisRaw("Horizontala");
        verticalInput = Input.GetAxisRaw("Verticala");
    }

    private void MovePlayer()
    {
        movementDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        rBody.AddForce(movementDirection.normalized * movementSpeed * 10f, ForceMode.Force);
    }
}
