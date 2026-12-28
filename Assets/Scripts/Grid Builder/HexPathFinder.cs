using UnityEngine;
using System.Collections.Generic;
public class HexPathFinder : MonoBehaviour
{
    public HexTileMapGenerator hexGrid;
     public int _movementRange = 5;
 

 private Tiles[,] _map;

    // Read the map when it is needed: GridManager only builds it in its own Start
    private bool LoadMap()
    {
        if(hexGrid == null)
        {
            hexGrid = GetComponentInChildren<HexTileMapGenerator>();
        }
        _map = hexGrid != null ? hexGrid.GetMap() : null;
        return _map != null;
    }

   private List<Tiles> GetTileNeighbors(Vector2Int _tilePos)
    {
        List<Tiles> _neighbors = new List<Tiles>();
        for(int x = -1 ; x <= 1; x++)
        {
            for(int y = -1 ; y <= 1 ; y++)
            {
                int posX = _tilePos.x + x; 
                int posY = _tilePos.y + y;

                if(posX >= 0 && posY >= 0 && posX < _map.GetLength(0) && posY < _map.GetLength(1) && 
                new Vector2Int(posX,posY) != _tilePos && _map[posX,posY] != null)
                {
                    _neighbors.Add(_map[posX,posY]);
                }
            }
        }
        return _neighbors;

    }

    

    private bool IsDiagonal(Tiles a, Tiles b)
    {
        int dx = Mathf.Abs(a._gridPos.x - b._gridPos.x );
        int dy = Mathf.Abs(a._gridPos.y - b._gridPos.y);
        return dx == 1 && dy == 1 ;
    }   

    private void ResetGridHighLight()
    {
        foreach (Tiles tile in _map)
        {
            if(tile != null && Tiles.SelectedTiles != tile)
            {
                tile._inMoveRange = false;
                tile.ChangeColor(tile._originalColor);
            }
        }
    }
public List<Tiles> GetHighLightRange(Vector2Int start, int range)
    {
        List<Tiles> _reachable = new List<Tiles>();
        if(!LoadMap()) return _reachable;

        ResetGridHighLight();
        Dictionary<Tiles,int> _costSoFar = new Dictionary<Tiles,int>();
        Queue<Tiles> _edge = new Queue<Tiles>();

        Tiles _startTiles = _map[start.x,start.y];
        _edge.Enqueue(_startTiles);
        _costSoFar[_startTiles] = 0; 

        while(_edge.Count>0)
        {
            Tiles _currentTiles = _edge.Dequeue();
            int _currentCost = _costSoFar[_currentTiles];
            foreach (Tiles neighbor in GetTileNeighbors(_currentTiles._gridPos))
            {
                int _stepCost = IsDiagonal(_currentTiles,neighbor) ? 5 : 1;
                int _newCost = _currentCost + _stepCost;
                
                if(_newCost <= range && (!_costSoFar.ContainsKey(neighbor) || _newCost <_costSoFar[neighbor]))
                {
                 _costSoFar[neighbor] = _newCost;
                 _edge.Enqueue(neighbor); 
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
