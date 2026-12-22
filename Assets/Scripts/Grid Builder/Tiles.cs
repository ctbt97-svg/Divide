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

  private void Start()
  {
    _tileRenderer = GetComponentInChildren<Renderer>();
  }

public void ChangeColor(Color _newColor)
  {
    _tileRenderer.material.color = _newColor; //change color
  }
  public void OnPointerEnter(PointerEventData eventData)
  {
    if(_selectedTiles != this)
    {
      ChangeColor(_highlightColor);  //selected - highlight color
    }
  }
  public void OnPointerExit(PointerEventData eventData)
  {
    if(_selectedTiles != this)
    {
      ChangeColor(_originalColor);  //
    }
  }
  public void OnPointerDown(PointerEventData eventData)
  {
    if (_selectedTiles != null && _selectedTiles != this)
    {
      _selectedTiles.ChangeColor(_selectedTiles._originalColor);
    }

    _selectedTiles = this;
    ChangeColor(_selectedColor);
  }

}
