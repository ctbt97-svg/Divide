using UnityEngine;


public class HighlightTarget : MonoBehaviour
{
    [SerializeField] private Color _glowcolor = Color.green;
    [SerializeField] private float _glowIntensity = 1.5f;

    private Renderer[] _renderer;
    private MaterialPropertyBlock _propertyBlock;

    private void Awake()
    {
        _renderer = GetComponentsInChildren<Renderer>();
        _propertyBlock = new MaterialPropertyBlock();
    }

    public void Highlight(bool _isHighlighted)
    {
        foreach (Renderer rend in _renderer)
        {
            rend.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor("_GlowColor", _isHighlighted ? _glowcolor * _glowIntensity : Color.black);
        rend.SetPropertyBlock(_propertyBlock);
        }
        
    }
   

    
    
}