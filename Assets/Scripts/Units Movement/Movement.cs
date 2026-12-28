using UnityEngine;
using System.Collections.Generic;
public class Movement : MonoBehaviour
{
   private Vector3 _targetPos;
   public Vector2Int _gridPos;
   public float _moveSpeed = 5f;
   private bool _isMoving = false;

  
   private const float Stopping_Distance = 0.01f;
 

void Update()
{
        HandleMovement();
}
 // Get coordinate of the grid to move 
public void MoveTo(Vector3 position ,Vector2Int gridPos)
{
    _targetPos = new Vector3(position.x, transform.position.y, position.z);

    _gridPos = gridPos;

    _isMoving = true;

}
private void HandleMovement()
    {
        if(!_isMoving)  return;

        transform.position = Vector3.MoveTowards(transform.position, _targetPos, _moveSpeed * Time.deltaTime);
        
    if(Vector3.Distance(transform.position,_targetPos) < Stopping_Distance)
    {
        transform.position = _targetPos;
        _isMoving = false;
    }
    
    
    }
 

}