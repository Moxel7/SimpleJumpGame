using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        public InputActionAsset InputActionAsset;
        
        private InputAction _moveAction;
        private InputAction _jumpAction;
        
        private Vector2 _movementDir;
        
        
        private Rigidbody2D _rigidbody;
        
        public float  walkSpeed = 5f;
        public float jumpForce = 3f;
        
        
        [SerializeField] private PlayerSensors groundSensor;
        [SerializeField] private PlayerSensors leftWallSensor;
        [SerializeField] private PlayerSensors rightWallSensor;
        public bool IsGrounded => groundSensor.isTouching;
        public bool IsTouchingLeftWall => leftWallSensor.isTouching;
        public bool IsTouchingRightWall => rightWallSensor.isTouching;

        private void OnEnable()
        {
            InputActionAsset.FindActionMap("Player").Enable();
        }

        private void OnDisable()
        {
            InputActionAsset.FindActionMap("Player").Disable();
        }

        private void Awake()
        {
            _moveAction = InputActionAsset.FindAction("Move");
            _jumpAction = InputActionAsset.FindAction("Jump");
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            _movementDir = _moveAction.ReadValue<Vector2>();

            if (_jumpAction.WasPressedThisFrame())
            {
                Debug.Log("Jump");
                Jump();
            }
            Debug.Log(_movementDir);
        }

        private void FixedUpdate()
        {
            Walking();
        }

        private void Walking()
        {
            float clampedMovement;
            //if touching left wall => x dir = 0 oder größer 0 x min = 0 
            if (IsTouchingLeftWall)
            {
                clampedMovement = Mathf.Clamp(_movementDir.x, 0, 1);
                _rigidbody.linearVelocity = new Vector2(clampedMovement * walkSpeed, _rigidbody.linearVelocity.y);
            } else if (IsTouchingRightWall)
            {
                clampedMovement = Mathf.Clamp(_movementDir.x, -1, 0);
                _rigidbody.linearVelocity = new Vector2(clampedMovement * walkSpeed, _rigidbody.linearVelocity.y);
            }
            else
            {
                _rigidbody.linearVelocity = new Vector2(_movementDir.x * walkSpeed, _rigidbody.linearVelocity.y);
            }
            //if touching right wall => x dir = 0 oder kleiner 0
            
        }

        private void Jump()
        {
            if (!IsGrounded) return;
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, 0f);
            _rigidbody.AddForce(jumpForce * Vector2.up, ForceMode2D.Impulse);
            Debug.Log("Velocity nach Jump: " + _rigidbody.linearVelocity);
        }
    }
}
