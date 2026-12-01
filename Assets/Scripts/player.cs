using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class player : MonoBehaviour
{

    Rigidbody2D rb;
    PlayerInput playerInput;
    SpriteRenderer sr;

    

    [SerializeField] float movementForce = 10f;
    [SerializeField] float jumpForce = 5f;

    Vector2 movementInput;
    public bool isGrounded;

    private CharacterController controlador;
    private PlayerInput input;
    private InputAction saltar;

    [Header("Camara")]
    [SerializeField] private Vector3 posicion = new Vector3(0.65f, 0.15f, -3f);
    [SerializeField] private float suavizado = 10f;

    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();

        //saltar = input.actions["Jump"];

        sr = GetComponent<SpriteRenderer>();

        Physics2D.queriesStartInColliders = false;

        isGrounded = false;

    }

    void Update()
    {
        movementInput = playerInput.actions["Move"].ReadValue<Vector2>();   
        Debug.Log($"Moviendome Update: {movementInput}");



        if (movementInput.x != 0f)
        {
            if (movementInput.x > 0f)
            {
                sr.flipX = false;
            }
            else
            {
                sr.flipX = true;
            }
        }

    }

    public void Jump (InputAction.CallbackContext context)
    {



        Debug.Log("Jump");


        if (context.performed && isGrounded)
        {
            
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }





    }
   
    void FixedUpdate()
    {


        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down);

        Debug.DrawRay(transform.position, Vector2.down * 1f, Color.red, 0.45f);

        if (hit.collider != null && hit.distance < 0.48f && rb.linearVelocityY < 0.01f)
        {
            isGrounded = true;
        }
        //Estamos tocando el suelo






        //Aplicamos la fuerza según el input 
        Debug.Log($"Moviendome: {movementInput}");
        rb.AddForce(Vector2.right * movementInput.x * movementForce);
    }

   

}