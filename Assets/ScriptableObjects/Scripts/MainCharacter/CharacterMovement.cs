using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    private Rigidbody2D _rigitbody2D;
    private Vector2 _movementInput;
    private Vector2 _movementDirection;
    [SerializeField] private float _movementSpeed;

    // Exports
    public Vector2 MovementDirection => _movementDirection;
    public bool IsMoving => _movementInput.magnitude > 0f;
    public bool CanMove { get; set; } = true;
    

    private void Awake()
    {
        _rigitbody2D = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (!CanMove)
        {
            _movementInput = Vector2.zero;
            _movementDirection = Vector2.zero;
            return;
        }

        _movementInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        // X axis
        if (_movementInput.x > 0f)
        {
            _movementDirection.x = 1f;
        }
        else if (_movementInput.x < 0f)
        {
            _movementDirection.x = -1f;
        }
        else
        {
            _movementDirection.x = 0f;
        }

        // Y axis
        if (_movementInput.y > 0f)
        {
            _movementDirection.y = 1f;
        }
        else if (_movementInput.y < 0f)
        {
            _movementDirection.y = -1f;
        }
        else
        {
            _movementDirection.y = 0f;
        }
    }

    private void FixedUpdate()
    {
        _rigitbody2D.MovePosition(_rigitbody2D.position + _movementDirection * _movementSpeed * Time.fixedDeltaTime);
    }
}
