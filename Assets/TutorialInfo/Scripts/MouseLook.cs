using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    public float valorantSensitivity = 0.5f; // Isi sesuai sens Valorant-mu
    public Transform playerBody;
    private float xRotation = 0f;
    private const float VALORANT_MULTIPLIER = 0.03f; 


    void Update()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * valorantSensitivity * VALORANT_MULTIPLIER;
        float mouseY = mouseDelta.y * valorantSensitivity * VALORANT_MULTIPLIER;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f); 

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }
}