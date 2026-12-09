using UnityEngine;
using UnityEngine.InputSystem;

public class MoveUnit : MonoBehaviour
{
    public static List<MoveUnit>  _moveTarget = new List<MoveUnit>;
    
    [SerializeField] private float _moveSpeed = 1.5f;
    
    private Vector3 target; 
    
    private bool selected; // player has selected unit or not;

    private void Start()
    {
        _moveTarget.Add(this);
        target = transform.position; 
    }

    private void Update()
    {
        if(InputSystem)
    }
}
