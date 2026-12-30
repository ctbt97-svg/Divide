using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CameraControl : MonoBehaviour
{
    public Movement _movementRange;
     [Header("Movement")]
    [SerializeField] private float _moveSpeed = 20f;
    [SerializeField] private float _acceleration = 10f;
    [SerializeField] private float _deceleration = 10f;

    [Header("Quad Boundary")]
    [SerializeField] private Renderer _boundaryQuad;
    [Tooltip("Inset margin so screen edges don't peek past the Quad at Y=22, FOV=60")]
    [SerializeField] private Vector2 _boundaryPadding = new Vector2(12f, 8f);

    [Header("Mouse Settings")]
    [Space(10)]
    [SerializeField] private float _edgeScrollingMargin = 15f;
    private Vector3 _velocity = Vector3.zero;
    private Vector2 _edgeScrollingInput;

    [Header("Zoom")]
    [SerializeField] private float _zoomSpeed = 0.5f;
    [SerializeField] private float _zoomSmoothing = 5f;
    private float _currentZoomSpeed = 0f;

    [Header("Components")]
    [SerializeField] private Transform _cameraTarget;
    [SerializeField] private CinemachineOrbitalFollow _orbitalFollow;

    #region Input
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private Vector2 _scrollInput;
    private bool _middleClickInput = false;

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
     float delTime = Time.unscaledDeltaTime;
        UpdateEdgeScrolling();
        UpdateMovement(delTime);
        ClampTargetToQuadBoundary();
        UpdateZoom(delTime);
    }

 #endregion


 #region Control Methods
 
 private void UpdateMovement( float delTime)
    {
        if (Camera.main == null || _cameraTarget == null) return;
       
         Vector3 forward = Camera.main.transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = Camera.main.transform.right;
        right.y = 0f;
        right.Normalize();
        
        
        
        Vector3 inputVector = new Vector3(_moveInput.x + _edgeScrollingInput.x, 0f,
            _moveInput.y + _edgeScrollingInput.y);
        
        Vector3  _targetVelocity = inputVector * _moveSpeed;
        
       if (inputVector.sqrMagnitude > 0.01f)
        {
            _velocity = Vector3.MoveTowards(_velocity, _targetVelocity, _acceleration * delTime);
        }
        else
        {
            _velocity = Vector3.MoveTowards(_velocity, Vector3.zero, _deceleration * delTime);
        }

        Vector3 motion = _velocity * delTime;
       
        _cameraTarget.position += forward * motion.z + right * motion.x;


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
 

 private void ClampTargetToQuadBoundary()
    {
        if (_boundaryQuad == null || _cameraTarget == null) return;

        Bounds quadBounds = _boundaryQuad.bounds;

        float minX = quadBounds.min.x + _boundaryPadding.x;
        float maxX = quadBounds.max.x - _boundaryPadding.x;
        float minZ = quadBounds.min.z + _boundaryPadding.y;
        float maxZ = quadBounds.max.z - _boundaryPadding.y;

        // Prevent min > max if padding is larger than the Quad
        if (minX > maxX) minX = maxX = quadBounds.center.x;
        if (minZ > maxZ) minZ = maxZ = quadBounds.center.z;

        Vector3 clampedPos = _cameraTarget.position;
        clampedPos.x = Mathf.Clamp(clampedPos.x, minX, maxX);
        clampedPos.z = Mathf.Clamp(clampedPos.z, minZ, maxZ);

        // Stop velocity pushing into a boundary wall so reversing feels responsive
        if (!Mathf.Approximately(clampedPos.x, _cameraTarget.position.x)) _velocity.x = 0f;
        if (!Mathf.Approximately(clampedPos.z, _cameraTarget.position.z)) _velocity.z = 0f;

        _cameraTarget.position = clampedPos;
    }

private void UpdateZoom(float delTime) 
    {
       if (_orbitalFollow == null) return;
        InputAxis axis = _orbitalFollow.RadialAxis;
        float _tagertZoomSpeed = 0f;
        if(Mathf.Abs(_scrollInput.y) >= 0.01f)
        {
            _tagertZoomSpeed = _zoomSpeed * _scrollInput.y;
        }
        
        _currentZoomSpeed = Mathf.Lerp(_currentZoomSpeed, _tagertZoomSpeed, _zoomSmoothing * delTime);
        axis.Value -= _currentZoomSpeed; 
        axis.Value = Mathf.Clamp(axis.Value, axis.Range.x, axis.Range.y);
        _orbitalFollow.RadialAxis = axis;
         
         // Reset scroll delta after consuming it
        _scrollInput = Vector2.zero;
        
    }

private void UpdateEdgeScrolling()
    {
        _edgeScrollingInput = Vector2.zero;

#if UNITY_EDITOR
        if (UnityEditor.EditorWindow.mouseOverWindow == null ||
            UnityEditor.EditorWindow.mouseOverWindow.GetType().Name != "GameView")
        {
            return;
        }
#endif

        if (!Application.isFocused || Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        if (mousePos.x <= _edgeScrollingMargin)
            _edgeScrollingInput.x = -1f;
        else if (mousePos.x >= Screen.width - _edgeScrollingMargin)
            _edgeScrollingInput.x = 1f;

        if (mousePos.y <= _edgeScrollingMargin)
            _edgeScrollingInput.y = -1f;
        else if (mousePos.y >= Screen.height - _edgeScrollingMargin)
            _edgeScrollingInput.y = 1f;
    }
    
 #endregion 
// Draw the inner camera target boundary in the Scene view for easy tuning
    private void OnDrawGizmosSelected()
    {
        if (_boundaryQuad == null) return;

        Bounds b = _boundaryQuad.bounds;
        Vector3 size = new Vector3(
            Mathf.Max(0f, b.size.x - _boundaryPadding.x * 2f),
            0.1f,
            Mathf.Max(0f, b.size.z - _boundaryPadding.y * 2f)
        );
        Vector3 center = new Vector3(b.center.x, _cameraTarget != null ? _cameraTarget.position.y : 0f, b.center.z);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(center, size);
    }
}
