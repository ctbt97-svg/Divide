using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class Player : MonoBehaviour
{
    [Header ("Movement")]
    [SerializeField] float _moveSpeed = 20f;
    [SerializeField] float _acceleration = 10f;
    [SerializeField] float _deceleration = 10f;
    public Movement _movementRange;

    //----------MouseSetting-----------
    [Space(10)]
    [SerializeField] float _edgeScrollingMarin = 15f;
    Vector3 _velocity = Vector3.zero;
    Vector2 _egdeScrollingInput; 
    private bool _hasMouseMovedInGame = false;
    private Vector2 _lastMousePos;

    // [Header ("Orbit")]
    // [SerializeField] float _orbitSensitive = 0.5f;
    // [SerializeField] float _orbitSmoothing = 5f;

    [Header ("Zoom")]
    [SerializeField] float _zoomSpeed = 0.5f;
    [SerializeField] float _zoomSmoothing = 5f;
    float _currentZoomSpeed = 0f;

    [Header ("Components")]
    [SerializeField] Transform _cameraTarget;
    [SerializeField] CinemachineOrbitalFollow _orbitalFollow; 
  #region Input

    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private Vector2 _scrollInput;
    bool _middleClickInput = false;
    

    private void OnMove(InputValue value )
    {
        _moveInput = value.Get<Vector2>();
    
    }

    private void OnLook(InputValue value)
    {
        _lookInput = value.Get<Vector2>();
    }

    private void OnScrollWheel(InputValue value)
    {
        _scrollInput = value.Get<Vector2>();
    }
    private void OnRotating(InputValue value)
    {
        _middleClickInput = value.isPressed;
        
    }

  #endregion

 #region Unity Methods
    
    
    private void LateUpdate()
    {
     // The first frames after loading can take seconds; cap them so the camera does not jump
     float _deltime = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
         UpdateEdgeScrolling();
        
        UpdateMovement(_deltime);
        // UpdateOrbit(_deltime);
        UpdateZoom(_deltime);
    }

 #endregion


 #region Control Methods
 
 private void UpdateMovement( float _delTime)
    {
        Vector3 foward = Camera.main.transform.forward;
        foward.y = 0f;
        foward.Normalize();

        Vector3 right = Camera.main.transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 _inputVector = new Vector3(_moveInput.x + _egdeScrollingInput.x, 0f, 
        _moveInput.y +_egdeScrollingInput.y);
        _inputVector.Normalize();
        
        Vector3 _targetVelocity =  _inputVector * _moveSpeed;
        
        if(_inputVector.sqrMagnitude >0.01f)
        {
            _velocity = Vector3.MoveTowards(_velocity, _targetVelocity, _acceleration * _delTime);
        }
        else
        {
            _velocity = Vector3.MoveTowards(_velocity, Vector3.zero, _deceleration * _delTime);
        }

        Vector3 motion = _velocity * _delTime;
       
        _cameraTarget.position += foward * motion.z + right * motion.x;


    }
 
 
//  private void UpdateOrbit(float _delTime )
//     {
//         Vector2 _orbitInput = _lookInput * ( _middleClickInput ? 1f : 0f);
//         _orbitInput *= _orbitSensitive;

//         InputAxis _horizontalAxis = _orbitalFollow.HorizontalAxis;
//         InputAxis _verticalAxis = _orbitalFollow.VerticalAxis;

//         // _horizontalAxis.Value += _orbitInput.x;
//         // _verticalAxis.Value -= _orbitInput.y;

//          _horizontalAxis.Value = Mathf.Lerp(_horizontalAxis.Value, _horizontalAxis.Value + _orbitInput.x, _orbitSmoothing * _delTime);
//          _verticalAxis.Value = Mathf.Lerp(_verticalAxis.Value, _verticalAxis.Value - _orbitInput.y, _orbitSmoothing * _delTime);   

//         _horizontalAxis.Value = Mathf.Clamp(_horizontalAxis.Value, _horizontalAxis.Range.x, _horizontalAxis.Range.y);
//         _verticalAxis.Value = Mathf.Clamp(_verticalAxis.Value, _verticalAxis.Range.x, _verticalAxis.Range.y);

//         _orbitalFollow.HorizontalAxis = _horizontalAxis;
//         _orbitalFollow.VerticalAxis = _verticalAxis;
//     }
 

private void UpdateZoom(float _delTime) 
    {
        InputAxis axis = _orbitalFollow.RadialAxis;
        float _tagertZoomSpeed = 0f;
        if(Mathf.Abs(_scrollInput.y) >= 0.01f)
        {
            _tagertZoomSpeed = _zoomSpeed * _scrollInput.y;
        }
        
        _currentZoomSpeed = Mathf.Lerp(_currentZoomSpeed, _tagertZoomSpeed, _zoomSmoothing * _delTime);
        axis.Value -= _currentZoomSpeed; 
        axis.Value = Mathf.Clamp(axis.Value, axis.Range.x, axis.Range.y);
        _orbitalFollow.RadialAxis = axis;
        
    }

private void UpdateEdgeScrolling()
    {
        // Reset before any early return, otherwise the last direction keeps moving the camera
        _egdeScrollingInput = Vector2.zero;
#if UNITY_EDITOR
    
    if (UnityEditor.EditorWindow.mouseOverWindow == null ||
        UnityEditor.EditorWindow.mouseOverWindow.GetType().Name != "GameView")
    {
        _hasMouseMovedInGame = false;
        return;
    }
#endif
         if (!Application.isFocused || Mouse.current == null) return;
        
        
        Vector2 _mousePos = Mouse.current.position.ReadValue();

        // The mouse reads (0, 0) until it first moves, which would count as the bottom-left corner
        if (!_hasMouseMovedInGame)
        {
            if (_mousePos == Vector2.zero || _mousePos == _lastMousePos)
            {
                _lastMousePos = _mousePos;
                return;
            }
            _hasMouseMovedInGame = true;
        }

        if(_mousePos.x <= _edgeScrollingMarin)
        {
           _egdeScrollingInput.x =  -1f;
        }
        else if (_mousePos.x >= Screen.width -_edgeScrollingMarin)
        {
            _egdeScrollingInput.x = 1f;
        } 
        if(_mousePos.y <= _edgeScrollingMarin)
        {
           _egdeScrollingInput.y =  -1f;
        }
        else if (_mousePos.y >= Screen.height -_edgeScrollingMarin)
        {
            _egdeScrollingInput.y = 1f;
        }
        //Debug.Log($"mousePos = {_mousePos} | edgeInput = {_egdeScrollingInput}");
    if (Mouse.current == null)
{
    //Debug.LogWarning("Mouse.current is null");
    _egdeScrollingInput = Vector2.zero;
    return;
}
    }
 #endregion 

}
