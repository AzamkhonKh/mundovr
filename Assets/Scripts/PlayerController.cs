using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;

/// <summary>
/// Base NPC class. Handles NPC state, dialogue, and animation.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private CharacterController _charcterController;
    public float MovementSpeed = 5f;
    public float RotationSpeed = 10f;
    public float Gravity = -30f;
    public float JumpForce = 10f;
    private float _rotationY, _rotationX, _verticalVelocity;
    private void Start()
    {
        _charcterController = GetComponent<CharacterController>();
    }

    public void Move(Vector2 moveVector)
    {
        bool isGrounded = _charcterController.isGrounded;

        if (isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }

        Vector3 move = transform.forward * moveVector.y + transform.right * moveVector.x;
        move = move * MovementSpeed;

        _verticalVelocity += Gravity * Time.deltaTime;
        move.y = _verticalVelocity;

        _charcterController.Move(move * Time.deltaTime);
    }
    public void Rotate(Vector2 rotationVector)
    {

        _rotationY += rotationVector.x * RotationSpeed * Time.deltaTime;
        _rotationX -= rotationVector.y * RotationSpeed * Time.deltaTime; // Invert for typical mouse Y-axis behavior

        _rotationX = Mathf.Clamp(_rotationX, -90f, 90f); // Clamp vertical rotation

        Quaternion yQuaternion = Quaternion.Euler(0f, _rotationY, 0f);
        Quaternion xQuaternion = Quaternion.Euler(_rotationX, 0f, 0f);

        transform.localRotation = yQuaternion * xQuaternion;
    }

    public void Jump()
    {
        if (_charcterController.isGrounded)
        {
            _verticalVelocity = JumpForce;
        }
    }
}