using UnityEngine;
using System.Collections.Generic;
public class HexPathFinder : MonoBehaviour
{
    public HexTileMapGenerator hexGrid;
     public int _movementRange = 5;
 

 private HexTileMapGenerator[,] _map;

    private void Start()
    {
        // if(hexGrid == null)
        // {
        //     hexGrid = GetComponentInParent<HexTileMapGenerator>();
        // }
        // if(hexGrid != null)
        // {
        //     _map = hexGrid.GetMap();
        // }
    }

   private List<HexGridData> GetTileNeighbors(Vector2Int _tilePos)
    {
        List<HexGridData> _neighbors = new List<HexGridData>();
        for(int x = -1 ; x <= 1; x++)
        {
            for(int y = -1 ; y <= 1 ; y++)
            {
                int posX = _tilePos.x + x; 
                int posY = _tilePos.y + y;

                if(posX >= 0 && posY >= 0 && posX <hexGrid._width && posY < hexGrid._height && 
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
