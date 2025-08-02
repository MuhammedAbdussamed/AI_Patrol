using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("CharacterProperties")]
    [SerializeField] private float speed;

    [Header("Variables")]
    private Vector2 moveDirection;

    [Header("References")]
    [SerializeField] private InputActionReference playerController;
    [SerializeField] private Rigidbody2D rb;

    void Start()
    {
        playerController.action.Enable();
    }

    void Update()
    {
        moveDirection = playerController.action.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * speed;
    }
}
