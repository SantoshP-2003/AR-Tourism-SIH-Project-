using UnityEngine;

public class ARCameraController : MonoBehaviour
{
    public Transform xrOrigin; // drag XR Origin (AR Rig) here
    public float moveSpeed = 0.2f;   // forward speed
    public float rotateSpeed = 45f;  // rotation per click in degrees

    // Called from Button OnClick
    public void MoveForward()
    {
        xrOrigin.position += xrOrigin.forward * moveSpeed;
    }

    public void RotateLeft()
    {
        xrOrigin.Rotate(0, -rotateSpeed, 0);
    }

    public void RotateRight()
    {
        xrOrigin.Rotate(0, rotateSpeed, 0);
    }
}
