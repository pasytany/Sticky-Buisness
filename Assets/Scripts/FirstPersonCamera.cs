using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonCamera : MonoBehaviour
{
    //Player object to keep track on
    public GameObject player;
    //Camera tuning
    public float turnSpeed = 129f;
    private float pitch;
    // Input System for mouse look(exposed in inspector for binding <mouse>/delta)
    public InputAction inputLook;

    private Vector2 mouseLook;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputLook.Enable();
    }

    // LateUpdate is called after Update
    void LateUpdate()
    {
        // camera in player position
        this.transform.position = player.transform.position;
        //transfer mouseInput in mouselook
        mouseLook = inputLook.ReadValue<Vector2>();
        // set pitch
        float nextPitch = pitch - Time.deltaTime * turnSpeed * mouseLook.y;
        if(nextPitch >= -70f && nextPitch <= 80f) pitch = nextPitch;

        // rotate camera 
        float yaw = player.transform.eulerAngles.y;
        this.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
