using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{

    public InputSystem_Actions inputs;

    public Vector3 moveInput;
    public float moveSpeed;

    public Rigidbody rb;

    public int KillsPerClick;

 
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        inputs = new InputSystem_Actions();

    }
    private void OnEnable()
    {
        inputs.Enable();
        inputs.Player.Move.started += OnMove;
        inputs.Player.Move.performed += OnMove;
        inputs.Player.Move.canceled += OnMove;

        inputs.Player.Attack.performed += OnAttack;

    }


    private void Disable()
    {
        inputs.Disable();
        inputs.Player.Move.started -= OnMove;
        inputs.Player.Move.performed -= OnMove;
        inputs.Player.Move.canceled -= OnMove;

    }


    void Start()
    {

    }

    void FixedUpdate()
    {


        transform.position += (Vector3)moveInput * moveSpeed * Time.deltaTime;


    }
    private void OnMove(InputAction.CallbackContext context)
    {
        Vector2 inputMove = context.ReadValue<Vector2>();
        moveInput = new Vector3(inputMove.x, 0, inputMove.y);
    }
    private void OnAttack(InputAction.CallbackContext context)
    {


        for (int i = 0; i < KillsPerClick; i++)
        {

            Enemy enemy = FindFirstObjectByType<Enemy>();


            if (enemy != null)
                Destroy(enemy.gameObject);

        }




    }

}

