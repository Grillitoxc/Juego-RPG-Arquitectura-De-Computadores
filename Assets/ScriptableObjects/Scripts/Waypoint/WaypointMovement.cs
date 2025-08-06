using UnityEngine;



public class WaypointMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    public bool canMove = false;
    
    [Header("Opciones extra")]
    [SerializeField] private bool disappearAtEnd = false;

    public Vector3 PointToMove => _waypoint.GetMovementPosition(_currentIndex);

    private Waypoint _waypoint;
    private int _currentIndex;
    private Vector3 lastPosition;

    private Animator animator;

    private void Start()
    {
        _currentIndex = 0;
        _waypoint = GetComponent<Waypoint>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!canMove) 
        {
            SetMoving(false);
            return;
        }
        bool moving = (transform.position - PointToMove).magnitude > 0.05f;
        SetMoving(moving);

        MoveCharacter();
        if (CheckActualPointReached())
        {
            UpdateIndex();
        }
    }

    private void SetMoving(bool moving)
    {
        if (animator != null)
            animator.SetBool("isMoving", moving);
    }

    public void EnableMovement()
    {
        canMove = true;
    }

    private void MoveCharacter()
    {
        transform.position = Vector3.MoveTowards(transform.position, PointToMove, speed * Time.deltaTime);
    }

    private bool CheckActualPointReached()
    {
        float distance = (transform.position - PointToMove).magnitude;
        if (distance < 0.1f)
        {
            lastPosition = transform.position;
            return true;
        }
        return false;
    }

    private void UpdateIndex()
    {
        if (_currentIndex < _waypoint.Points.Length - 1)
        {
            _currentIndex++;
        }
        else
        {
            canMove = false;
            if (disappearAtEnd)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
