using UnityEngine;
using System.Collections.Generic;
using System.Numerics;

public class GridManager : MonoBehaviour
{
[Header("Map Setting")]
    [SerializeField] private HexGridData _hexGrid;
    [SerializeField] private GameObject _gridPref;
    [SerializeField] HexTileMapGenerator _hexTileMapGenerator;

    
[Header("Type")]
    private Tiles[,] _map; 
    
    private void Start()
    {
        if (_hexGrid == null)
        {
            _hexGrid = GetComponentInParent<HexGridData>();
        }

        if (_hexGrid != null)
        {
            if (_hexTileMapGenerator == null)
            {
                _hexTileMapGenerator = GetComponentInChildren<HexTileMapGenerator>();
            }

            if (_hexTileMapGenerator == null)
            {
               
                return;
            }

            _hexTileMapGenerator.CreateHexMap();
            return;
        }

    }
   

   

}
