using UnityEngine;

public class Player : MonoBehaviour
{
    private PlayerControls  _playerControls;

    [SerializeField]
    private Vector2         _playerDirection;

    private Rigidbody2D     _playerRB2D;
    private Animator        _playerAnimator;
    public float            _playerSpeed;

    void Awake()
    {
        _playerControls = new PlayerControls();
        _playerAnimator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _playerControls.Enable();
    }

    private void OnDisable()
    {
        _playerControls.Disable();
    }

    void PlayerInput()
    {
        _playerDirection = _playerControls.Player.Move.ReadValue<Vector2>();

        _playerAnimator.SetInteger("IdTransition",1);

        PLayerFlip();
    }

    void Start()
    {
        _playerRB2D = GetComponent<Rigidbody2D>();
    }
    

    void Update()
    {
        PlayerInput();

        if (_playerDirection.sqrMagnitude > 0)
        {
            _playerAnimator.SetInteger("IdTransition", 2);
        }
        else
        {
            _playerAnimator.SetInteger("IdTransition", 1);
        }
    }

    private void FixedUpdate()
    {
        PlayerMove();
    }

    void PlayerMove()
    {
            _playerRB2D.MovePosition(_playerRB2D.position + _playerDirection * (_playerSpeed * Time.deltaTime));
    }

    void PLayerFlip()
    {
        if(_playerDirection.x < 0) // True
        {
            transform.eulerAngles = new Vector2(0,0);
        }
        else if(_playerDirection.x > 0)
        {
            transform.eulerAngles = new Vector2(0,180);
        }

    }

}