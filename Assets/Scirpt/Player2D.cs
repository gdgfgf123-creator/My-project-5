using UnityEngine;
using UnityEngine.InputSystem;

public class Player2D : MonoBehaviour
{
    public float speed = 5f;
    [SerializeField]private float JumpFoce = 450f;
    private Rigidbody2D _rb;
    private float _MoveInput;
    
    private bool _isGrouded;
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    
    void Update()
    {
        if(Keyboard.current != null)
        {
            _MoveInput = (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0);
        }
        _rb.linearVelocity = new Vector2(_MoveInput * speed,_rb.linearVelocity.y);
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _rb.AddForce(new Vector2(_rb.linearVelocity.x, JumpFoce));
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            _isGrouded = true;
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrouded = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrouded = false;
        }
    }
    
}
