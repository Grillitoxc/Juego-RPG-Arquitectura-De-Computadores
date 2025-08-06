using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    // Layers
    [SerializeField] private string _layerIdle;
    [SerializeField] private string _layerWalk;


    private Animator _animator;
    private CharacterMovement _characterMovement;
    private readonly int _xDirection = Animator.StringToHash("X");
    private readonly int _yDirection = Animator.StringToHash("Y");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _characterMovement = GetComponent<CharacterMovement>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        LayerUpdate();

        if (_characterMovement.IsMoving == false)
        {
            return;
        }
            
        _animator.SetFloat(_xDirection, _characterMovement.MovementDirection.x);
        _animator.SetFloat(_yDirection, _characterMovement.MovementDirection.y);
    }

    private void LayerActivate(string layerName)
    {
        for (int i = 0; i < _animator.layerCount; i++)
        {
            _animator.SetLayerWeight(i, 0);
        }

        _animator.SetLayerWeight(_animator.GetLayerIndex(layerName), 1);
    }

    private void LayerUpdate() {
        if (_characterMovement.IsMoving)
        {
            LayerActivate(_layerWalk);
        }
        else
        {
            LayerActivate(_layerIdle);
        }
    }
}
