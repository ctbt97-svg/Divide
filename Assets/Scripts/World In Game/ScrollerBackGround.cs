using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
[RequireComponent(typeof(MeshRenderer))]
public class ScrollerBackGround : MonoBehaviour
{
    [SerializeField] private Vector2 scrollSpeed = new Vector2(0.05f, 0.05f);

    private Material backgroundMaterial;
    private Vector2 currentOffset;

    private void Awake()
    {
        // Creates a runtime material instance so it doesn't modify the project asset
        backgroundMaterial = GetComponent<MeshRenderer>().material;
    }

    private void Update()
    {
        currentOffset += scrollSpeed * Time.deltaTime;
        currentOffset.x %= 1f;
        currentOffset.y %= 1f;

        backgroundMaterial.mainTextureOffset = currentOffset;
    }

    private void OnDestroy()
    {
        // Clean up the runtime material instance
        if (backgroundMaterial != null)
        {
            Destroy(backgroundMaterial);
        }
    }

}




