using UnityEngine;
using System.Collections.Generic;
   
   [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]

public class HexTileMapGenerator : MonoBehaviour
{

    [SerializeField] private HexGridData hexGrid;

     private readonly List<GameObject> _generatedTiles = new List<GameObject>();

    // Tiles by grid position, null until CreateHexMap has run
    private Tiles[,] _map;

    public Tiles[,] GetMap()
    {
        return _map;
    }

public void CreateHexMap()
    {
        if (hexGrid == null)hexGrid = GetComponentInParent<HexGridData>();
       
        if (hexGrid == null)return;
       

        if (hexGrid._width <= 0 || hexGrid._height <= 0 || hexGrid._hexSize <= 0f) return;
       

        if (hexGrid._hexPrefab == null)return;
      
        ClearHexMap();
        _map = new Tiles[hexGrid._width, hexGrid._height];

        for (int y = 0; y < hexGrid._height; y++)
        {
            for (int x = 0; x < hexGrid._width; x++)
            {
                Vector3 localPosition = HexMatrixs.Center(hexGrid._hexSize, x, y, hexGrid.Orientation);
                GameObject tileObject = Instantiate(hexGrid._hexPrefab);
                tileObject.transform.SetParent(transform, false);
                tileObject.transform.localPosition = localPosition;
                tileObject.name = $"Hex {x},{y}";

                Tiles tile = tileObject.GetComponent<Tiles>();
                if (tile != null)
                {
                    tile.Initialize(new Vector2Int(x, y));
                    _map[x, y] = tile;
                }

                _generatedTiles.Add(tileObject);
            }
        }
    }

    public void ClearHexMap()
    {
        for (int i = _generatedTiles.Count -1 ; i >= 0 ; i--)
        {
            if (_generatedTiles[i] != null)
            {
                if(Application.isPlaying)
                {
                    Destroy(_generatedTiles[i]);
                }
                DestroyImmediate(_generatedTiles[i]);
            }
        }

        _generatedTiles.Clear();
    }

}
