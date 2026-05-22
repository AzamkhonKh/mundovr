using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

/// <summary>
/// Controls camera movement based on mouse input.
/// </summary>
public class CameraController : MonoBehaviour
{
    [SerializeField]
    private float _sensitivity;
    private Vector2 _mouseInput;
    private float _pitch;
    private void Start()
    {
        _pitch = transform.eulerAngles.x;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void LateUpdate()
    {
        transform.Rotate(Vector3.up, _mouseInput.x * _sensitivity * Time.deltaTime);

        _pitch -= _mouseInput.y * _sensitivity * Time.deltaTime;
        _pitch = Mathf.Clamp(_pitch, -90f, 90f);

        Quaternion pitchRotation = Quaternion.Euler(_pitch, 0, 0);
        transform.localRotation = pitchRotation;
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        _mouseInput = context.ReadValue<Vector2>();
    }
}