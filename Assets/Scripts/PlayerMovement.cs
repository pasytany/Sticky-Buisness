using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //Void bug handeling
    private float yRespawn = -15.0f;
    //Movement tuning (editable in inspector)
    public float speed;
    public float sprintSpeed;
    public float turnSpeed;
    public float jumpForce;
    public float gravityModifier = 1.0f;
    // Input System (exposed in inspector for binding(WASD/Arrow Keys))
    public InputAction inputMove;
    //Input System sprint(exposed in inspector for binding STRG)
    public InputAction inputSprint;
    //Input System for jumping on y(exposed in inspector for binding(Space))
    public InputAction inputJump;
    // Input System for mouse look(exposed in inspector for binding <mouse>/delta)
    public InputAction inputLook;
    //Current input value (x = left/right, y = forward/back), not in inspector
    private Vector2 playerMove;
    //Current mouse value, not in inspector
    private Vector2 mouseLook;
    //Controll Jump
    private float verticalVelocity;
    private CharacterController controller;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        controller = GetComponent<CharacterController>();
        //enable to read inputs
        inputMove.Enable();
        inputLook.Enable();
        inputSprint.Enable();
        inputJump.Enable();
        //Cursor pre setting
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        // Error Handeling falling in void
        if(transform.position.y < yRespawn)
        {
            verticalVelocity = 0;
            controller.enabled = false;
            transform.position = new Vector3(0, 1.1f, 0);
            controller.enabled = true;
        }
        //Read the 2D vector from the inputMove(x: horizontal, y: vertical)
        playerMove = inputMove.ReadValue<Vector2>();
        //Read mouse delta for left/right rotation
        mouseLook = inputLook.ReadValue<Vector2>();
        //Rotate arround local y, using  x component from mouse
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * mouseLook.x);
        float speedCalc = (inputSprint.IsPressed()) ? sprintSpeed : speed; 
        Vector3 move = (transform.right * playerMove.x + transform.forward * playerMove.y) * speedCalc;
        if(controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        if (inputJump.triggered && controller.isGrounded)
        {
            verticalVelocity = jumpForce;

        }
        verticalVelocity += Physics.gravity.y * gravityModifier * Time.deltaTime;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime); 
    }

}
