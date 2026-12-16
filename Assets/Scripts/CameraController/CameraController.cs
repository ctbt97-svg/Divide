using UnityEngine;
using UnityEngine.InputSystem;
public class CameraController : MonoBehaviour
{
   
    //---------Movement-----------//
    [SerializeField] private float _fastMoveSpeed;
    [SerializeField] private float _normalSpeed;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _moveTime;
    
    //--------Rotation------------//
    [SerializeField] private float _rotationAmount;


    //---------Set up-----------//
     [SerializeField]private Vector3 _newPosition;
    [SerializeField] private Quaternion _rotation;
     
     //---------Input-----------//
     private InputAction _moveAction;
     private InputAction _customAction;
    


    private void Start()
    {
        _moveAction = InputSystem.actions["Move"];
        _moveAction.Enable();
        
        _customAction = InputSystem.actions["Custom"];
        _customAction.Enable();
        
        _newPosition = transform.position;
        _rotation = transform.rotation;
    }

    private void Update()
    {
        HandleMovementCameraInput();
        
        
    }

    private void HandleMovementCameraInput()
    {
        bool _isFastMove = _customAction != null && _customAction.IsPressed();
        _moveSpeed = _isFastMove ? _fastMoveSpeed : _normalSpeed;
        
        Vector2 inputVector = _moveAction.ReadValue<Vector2>();
        
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();
        
        
        Vector3 direction = (forward * inputVector.y) + (right * inputVector.x);
        _newPosition += direction * _moveSpeed * Time.deltaTime; 
       
        transform.position = Vector3.Lerp(transform.position, _newPosition, _moveTime * Time.deltaTime);
    }
    

   

}
