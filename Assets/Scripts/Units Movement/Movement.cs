using UnityEngine;
using System.Collections.Generic;
public class Movement : MonoBehaviour
{
   private Vector3 _targetPos;
   public Vector2Int _gridPos;
   public float _moveSpeed = 5f;
   private bool _isMoving = false;

   public int _movementRange = 5;

   private const float Stopping_Distance = 0.01f;

 public bool _inMoveRange = false;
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
 private List<HexTileMapGenerator> GetTileNeighbors(Vector2Int _tilePos)
    {
        List<HexTileMapGenerator> _neighbors = new List<HexTileMapGenerator>();
        for(int x = -1 ; x <= 1; x++)
        {
            for(int y = -1 ; y <= 1 ; y++)
            {
                int posX = _tilePos.x + x; 
                int posY = _tilePos.y + y;

                if(posX >= 0 && posY >= 0 && posX <_hexGrid._width && posY < _hexGrid._height && 
                new Vector2Int(posX,posY) != _tilePos)
                {
                    _neighbors.Add(_map[posX,posY]);
                }
            }
        }
        return _neighbors;

    }

    

    private bool IsDiagonal(HexTileMapGenerator a, HexTileMapGenerator b)
    {
        int dx = Mathf.Abs(a._gridPos.x - b._gridPos.x );
        int dy = Mathf.Abs(a._gridPos.y - b._gridPos.y);
        return dx == 1 && dy == 1 ;
    }   

    private void ResetGridHighLight()
    {
        foreach (Tiles tile in _map)
        {
            if(!Tile._selectedTiles != tile)
            {
                tile._inMoveRange = false;
                tile.ChangeColor(tile.originalColor);
            }
        }
    }
public List<Tiles> GetHighLightRange(Vector2 start, int range)
    {
        ResetGridHighLight();
        List<Tiles> _reachable = new List<Tiles>();
        Dictionary<Tiles,int> _costSoFar = new Dictionary<Tiles,int>();
        Queue<Tiles> _edge = new Queue<Tiles>();

        Tiles _startTiles = map[start.x,start.y];
        _edge.Enqueue(_startTiles);
        _costSoFar[_startTiles] = 0; 

        while(_edge.Count>0)
        {
            Tiles _currentTiles = _edge.Dequeue();
            int _currentCost = _costSoFar[_currentTiles];
            foreach (Tiles neighbor in GetTileNeighbors(_currentTiles._gridPos))
            {
                int _stepCost = IsDiagonal(_currentTiles,_neighbor) ? 5 : 1;
                int _newCost = _currentCost + _stepCost;
                
                if(_newCost <= range && (!_costSoFar.ContainsKey(neighbor) || _newCost <_costSoFar[neighbor]))
                {
                 _costSoFar[neighbor] = _newCost;
                 edge.Enqueue(neighbor); 
                 if(!_reachable.Contains(neighbor) && neighbor != _startTiles)
                    {
                        _reachable.Add(neighbor);
                        neighbor._inMoveRange = true;
                    }  
                }

            }
        }
        return _reachable;
    }
public void HighLightMoveRange(Tiles start, int range)
    {
        List<Tiles> reachAble = GetHighLightRange(start._gridPos, range);
        foreach(Tiles tiles in reachAble)
        {
            tiles.ChangeColor(Color.red);
        }
     }

}