using UnityEngine.EventSystems;
using UnityEngine;
public class Tiles : MonoBehaviour , IPointerEnterHandler, IPointerExitHandler,IPointerDownHandler
{
  public Vector2Int _gridPos;
  
  [Header("Color")]
  public Color _originalColor;
  public Color _highlightColor = Color.green;

  public Color _selectedColor = Color.yellow;

  private Renderer _tileRenderer;
  private static Tiles _selectedTiles;
  public static Tiles SelectedTiles => _selectedTiles;
 //--------movement range----
 public  Movement _movementRange;
 public bool _inMoveRange = false;




  private void Start()
  {
    if (_tileRenderer == null)
    {
      _tileRenderer = GetComponentInChildren<Renderer>();
    }
  }

public void Initialize(Vector2Int gridPosition)
  {
    _gridPos = gridPosition;
    _tileRenderer = GetComponentInChildren<Renderer>();
    if (_tileRenderer != null)
    {
      _originalColor = _tileRenderer.material.color;
    }
  }

public void ChangeColor(Color _newColor)
  {
    if (_tileRenderer != null)
    {
      _tileRenderer.material.color = _newColor;
    }
  }
  public void OnPointerEnter(PointerEventData eventData)
  {
    if(_selectedTiles != this)
    {
      ChangeColor(_movementRange?Color.red :_highlightColor);  //selected - highlight color
    }
  }
  public void OnPointerExit(PointerEventData eventData)
  {
    if(_selectedTiles != this)
    {
      ChangeColor(_originalColor);  //
    }
  }
  
  //To do using input system to maximize click actions
  public void OnPointerDown(PointerEventData eventData)
  {
    if (_selectedTiles != null && _selectedTiles != this)
    {
      _selectedTiles.ChangeColor(_selectedTiles._originalColor);
    }

    _selectedTiles = this;
    ChangeColor(_selectedColor);

    HexPathFinder _pathFinder = FindAnyObjectByType<HexPathFinder>();
    if (_pathFinder != null)
    {
      _pathFinder.HighLightMoveRange(this, _pathFinder._movementRange);
    }
  }

}
