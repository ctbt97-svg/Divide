using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class GameManagement : MonoBehaviour
{
   [Header("Raycast & Layer")]
   [SerializeField] private LayerMask _playerLayer;
    [SerializeField] private LayerMask _groundLayer;

   [Header("Pointing")]
   [SerializeField] private Camera _mainCamera;
   [SerializeField] private GameObject _selectedTarget;
   [SerializeField] private NavMeshAgent _selectedTargetAgent;
   
   [Header("Settings")]
   [SerializeField] private float _raycastDistance = 100f; // Maximum distance for raycasting
   [SerializeField] private float _moveSpeed = 5f; // Speed at which the target moves
   
   //------Input Actions------//
   private HighlightTarget _currentHighlightTarget;
   private InputAction _playerMovement;

   private InputAction _selectecAction;
   private InputAction _moveAction;
   public static event System.Action<GameObject> OnTargetSelected;
    
    private void Awake()
    {
        if(_mainCamera == null)
        {
            _mainCamera = Camera.main;
        }
    }
  
    private void Start()
    {
     
        _playerMovement = InputSystem.actions["PlayerMovement"];
        _playerMovement.Enable();
     
    }
    private void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            SelectTarget();
        }
        if(Mouse.current.rightButton.wasPressedThisFrame)
        {
            MoveTarget();
        }
    }
    
    


    private void SelectTarget()
    {
        Ray ray = _mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        
        bool _hasHit = Physics.Raycast(ray, out RaycastHit hitInfo, _raycastDistance, _playerLayer);
        
        if(_hasHit)
        {
          bool _isTargertIsOnNavMesh = NavMesh.SamplePosition(hitInfo.point, out NavMeshHit navHit, _raycastDistance, NavMesh.AllAreas);
            
            if(_isTargertIsOnNavMesh)
            {
             // Remove highlight from the previously highlighted target
             
             if(_currentHighlightTarget != null)
             {
                _currentHighlightTarget.Highlight(false);
             }
             _currentHighlightTarget = hitInfo.collider.GetComponentInParent<HighlightTarget>(); 
                
            //-------Highlight the new target -----//
            if(_currentHighlightTarget != null)
            {
                    _currentHighlightTarget.Highlight(true); 
            }
               _selectedTarget = hitInfo.collider.gameObject;
                _selectedTargetAgent = _selectedTarget.GetComponent<NavMeshAgent>();
                OnTargetSelected?.Invoke(_selectedTarget); 
            }
        }


    }
    private void MoveTarget()
    {
        if(_selectedTarget != null && _selectedTargetAgent != null)
        {
            Ray ray = _mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            
            if(Physics.Raycast(ray, out RaycastHit hitInfo,_raycastDistance, _groundLayer))
            {
                if(NavMesh.SamplePosition(hitInfo.point, out NavMeshHit navHit, _raycastDistance, NavMesh.AllAreas))
                {
                    _selectedTargetAgent.SetDestination(navHit.position);
                }
            }
        }
    }
}
