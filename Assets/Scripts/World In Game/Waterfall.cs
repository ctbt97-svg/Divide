using UnityEngine;

public class Waterfall : MonoBehaviour
{
    [Header("Renderers")]
    [SerializeField] private Renderer _topWaterRenderer;
    [SerializeField] private Renderer _waterfallCurtainRenderer;

    [Header("Scroll Speeds")]
    [SerializeField] private Vector2 _topScrollSpeed = new Vector2(0f, -0.15f);
    [SerializeField] private Vector2 _fallScrollSpeed = new Vector2(0f, -0.65f);

    [Header("Foam Shimmer")]
    [SerializeField] private float _shimmerSpeed = 3f;
    [SerializeField] private float _shimmerAmount = 0.03f;

    private Material _topMat;
    private Material _fallMat;
    private Vector2 _topOffset;
    private Vector2 _fallOffset;
    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

    private void Awake()
    {
        if (_topWaterRenderer != null) _topMat = _topWaterRenderer.material;
        if (_waterfallCurtainRenderer != null) _fallMat = _waterfallCurtainRenderer.material;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (_topMat != null)
        {
            _topOffset.x = Mathf.Repeat(_topOffset.x + _topScrollSpeed.x * dt, 1f);
            _topOffset.y = Mathf.Repeat(_topOffset.y + _topScrollSpeed.y * dt, 1f);
            _topMat.SetTextureOffset(BaseMapId, _topOffset);
        }

        if (_fallMat != null)
        {
            // Subtle horizontal wobble makes falling water look less rigid
            float wobble = Mathf.Sin(Time.time * _shimmerSpeed) * _shimmerAmount;
            _fallOffset.x = wobble;
            _fallOffset.y = Mathf.Repeat(_fallOffset.y + _fallScrollSpeed.y * dt, 1f);
            _fallMat.SetTextureOffset(BaseMapId, _fallOffset);
        }
    }

    private void OnDestroy()
    {
        if (_topMat != null) Destroy(_topMat);
        if (_fallMat != null) Destroy(_fallMat);
    }
}
