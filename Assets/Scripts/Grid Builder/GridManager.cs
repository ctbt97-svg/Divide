using UnityEngine;

public class GridManager : MonoBehaviour
{
[Header("Map Setting")]
    [SerializeField] private int _rows = 10;
    
    [SerializeField ] private int _colums = 10;
    
    [SerializeField] private GameObject _gridPref;

    [SerializeField] private float _tileSpacing = 2f;

[Header("Material")]
[SerializeField] private Material _lightMaterial;
[SerializeField] private Material _darkMaterial;

[Header("Type")]
    private Tiles[,] _map; 
    
    private void Start()
    {
        _map = new Tiles [_rows, _colums] ;
        GridGenerator();
    }

    private void GridGenerator()
    {
        for(int i = 0 ; i < _rows ; i++)
        {
            for (int j = 0 ; j <_colums ; j++)
            {
                Vector3 _tilePos = new Vector3(i -(_rows - 1)/2 * _tileSpacing, 0 , j - 
                (_colums -1) *_tileSpacing / 2 );
                
                GameObject _tiles = Instantiate(_gridPref, _tilePos , Quaternion.identity);
                _tiles.name = $"Tile {i},{j}";
                _tiles.transform.SetParent(transform);


                Renderer _renderer = _tiles.GetComponentInChildren<Renderer>();
                _renderer.material = new Material((i + j) % 2 == 0 ? _lightMaterial : _darkMaterial);

                Tiles _tilesScript = _tiles.GetComponent<Tiles>();
                _tilesScript._gridPos = new Vector2Int(i,j);
                _tilesScript._originalColor = _renderer.material.color;
                
                _map[i,j] = _tilesScript;


            }
        }
    }

}
