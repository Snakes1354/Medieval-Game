using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player; // Player's transform
    public float mouseSensitivity = 2f; // Sensitivity of mouse movement
    private float cameraVerticalRotation = 0f; // Stores the vertical rotation of the camera


    void Update()
    {
        // Collect Mouse Input
        float inputX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float inputY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotate the Camera around its local X axis (up and down movement)
        cameraVerticalRotation -= inputY;
        // Clamp the vertical rotation to prevent flipping the camera over
        cameraVerticalRotation = Mathf.Clamp(cameraVerticalRotation, -90f, 90f);
        // Apply the rotation to the camera's local Euler angles in the X axis
        transform.localEulerAngles = new Vector3(cameraVerticalRotation, transform.localEulerAngles.y, 0f);

        // Rotate the Player Object and the Camera around its Y axis (left and right movement)
        // We rotate the player instead of the camera to avoid issues with the player's orientation
        player.Rotate(Vector3.up * inputX);
    }
}