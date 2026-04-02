using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigidbody2d;
    Vector2 move;
    public float MovementSpeedMult = 3.0f;
    public InputAction MoveAction;
    Animator animator;
    Vector2 moveDirection = new Vector2(1,0);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rigidbody2d = GetComponent<Rigidbody2D>();

        if (MoveAction == null)
        {
            Debug.LogError("MoveAction is not assigned in PlayerController.");
        }
        else
        {
            MoveAction.Enable();
        }
    }

    // Update is called once per frame
    void Update()
    {
        move = MoveAction.ReadValue<Vector2>(); // prevent stuttering
        

        if(!Mathf.Approximately(move.x , 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        {
            // sets the moveDirection to the last movement values provided.
            moveDirection.Set(move.x, move.y); // critical for preventing snapping of idle animations to front-facing
            // makes diagonal movement consistent, where the "length" isn't important but direction facing is
            moveDirection.Normalize(); 
        }

        animator.SetFloat("Look X", moveDirection.x);
        animator.SetFloat("Look Y", moveDirection.y);
        animator.SetFloat("Speed", move.magnitude);
    }

    void FixedUpdate()
    {
        Vector2 position = rigidbody2d.position + move * MovementSpeedMult * Time.deltaTime;
        rigidbody2d.MovePosition(position);
    }
}
