using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float moveSpeed=10f;
    public float jumpForce = 10f;
    public float gravity = -9.81f;

    CharacterController controller;
    float yVelocity;

    public Transform cameraHolder;
    public float mouseSensetivity;
    public float minPitch;
    public float maxPitch;
    float xRotation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        controller=GetComponent<CharacterController>();
    }

    
    void Update()
    {
        Move();
        Look();
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 moveDir = transform.right * x + transform.forward * z;

        if(controller.isGrounded && yVelocity < 0)
        {
            yVelocity = 0;
        }

        if(Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            yVelocity = Mathf.Sqrt(-2f * jumpForce * gravity);
        }
        yVelocity += gravity * Time.deltaTime;

        Vector3 velocity = moveDir * moveSpeed  + Vector3.up * yVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    void Look()
    {
        float x=Input.GetAxis("Mouse X")*mouseSensetivity*Time.deltaTime;
        float y=Input.GetAxis("Mouse Y")*mouseSensetivity*Time.deltaTime;

        xRotation -= y;
        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * x);
    }
}
