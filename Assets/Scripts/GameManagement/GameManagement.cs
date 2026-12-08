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

   [SerializeField] private Camera _mainCamera;
   [SerializeField] private GameObject _selectedTarget;
    [SerializeField] private NavMeshAgent _selectedTargetAgent;
   
   private InputAction _playerMovement;
    
    private void Start()
    {
     _cam = Camera.main;
     
     _playerMovement = InputSystem.actions["PlayerMovement"];
     _playerMovement.Enable();
        
    }
    
    private void Update()
    {
        HandleSelectTargetInput();
    }


     private void HandleSelecteTargetInput(InputAction.CallbackContext context)
    {
         string _buttonName = context.action.name;
         
         if(_buttonName == "Left Button")
        {
               SelectTarget();
        }
        else if(_buttonName == "Right Button")
        {
            MoveTarget();
        }

    }

    private void SelectTarget()
    {
        RaycastHit hitInfo;
        Ray ray = _cam.ScreenPointToRay(Input.mousePosition);
        if()
    }
}
