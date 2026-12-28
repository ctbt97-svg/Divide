using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;


[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer),typeof(MeshCollider))]//[ExecuteInEditMode]
public class HexGridGenerator : MonoBehaviour
{
   [SerializeField] public LayerMask _gridLayer;
   [SerializeField] public HexGridData _hexGrid;
   
   
   private MeshFilter _meshFilter;
   private MeshCollider _meshCollider;
   
   private readonly List<GameObject> _generatedTiles = new List<GameObject>();
   
   
   
   
   private void Awake() //depending on the order of execution of scripts, Awake is called before Start, so we can use it to initialize variables or set up references to other components.
   {
     CacheComponents();
    
   }
#if UNITY_EDITOR
   private void CacheComponents()
    {
        if (_meshFilter == null) _meshFilter = GetComponent<MeshFilter>();
        if (_meshCollider == null) _meshCollider = GetComponent<MeshCollider>();
        if (_hexGrid == null) _hexGrid = GetComponentInParent<HexGridData>();
    }

    public void CreateHexMesh()
    {
        CacheComponents();
        if(_hexGrid == null) return;
        CreateHexMesh(_hexGrid._width, _hexGrid._height, _hexGrid._hexSize,_hexGrid.Orientation, _gridLayer);
    }

   public void CreateHexMesh(int width, int height, float hexSize, HexGridData.HexOrientation orientation, LayerMask gridLayer)
   {
    CreateHexMesh();
     ClearHexGridMesh(); // Clear the existing mesh before generating a new one
     Vector3[] vertices = new Vector3[7 * width * height]; // 7 vertices per hex (6 corners + center)
     for(int z = 0; z < height ; z++)
      {
         for(int x = 0; x < width; x++)
         {
            Vector3 centrePoint = HexMatrixs.Center(hexSize, x, z, orientation); // Calculate the center point of the hexagon based on its size, position, and orientation
            vertices[(z * width +x) * 7] = centrePoint ;
            for(int s = 0 ; s < HexMatrixs.WrapCorners(hexSize, orientation).Length;s++)// Loop through the corners of the hexagon and assign them to the vertices array
            {
               vertices[(z * width + x) * 7 + s + 1] = centrePoint + HexMatrixs.WrapCorners(hexSize, orientation)[s % 6];// Add the corner vertices to the array, offset by the center point
            }
         }
      }
      int[] triangles = new int [3 *6 * width * height]; // 6 triangles per hex, 3 indices per triangle
      for(int z = 0; z < height ; z++)
      {
         for (int x = 0; x < width; x++)
         {
            for (int s = 0; s < HexMatrixs.WrapCorners(hexSize, orientation).Length; s++)
            {
             int cornerIndex = s + 2 > 6 ? s + 2 -6 : s + 2; //wrap around to the first corner if we reach the last corner  
               triangles[ 3 * 6 * (z * width  + x) + s * 3 + 0 ] = (z * width + x) * 7; // Center vertex index]
               triangles[ 3 * 6 * (z * width  + x) + s * 3 + 1 ] = (z * width + x) * 7 + s +1; // Current corner vertex index
               triangles[ 3 * 6 * (z * width  + x) + s * 3 + 2 ] = (z * width + x) * 7 + cornerIndex; // Next corner vertex index
            }
         }
      }
   
      Mesh mesh = new Mesh{name = "_hexMesh"};
      mesh.vertices = vertices;
      mesh.triangles = triangles;
      mesh.RecalculateNormals();
      mesh.RecalculateBounds();
      mesh.Optimize();
      mesh.RecalculateUVDistributionMetrics(); // Custom method to recalculate UV distribution for the mesh

      GetComponent<MeshFilter>().sharedMesh = mesh;
      GetComponent<MeshCollider>().sharedMesh = mesh; // Assign the generated mesh to the Mesh

      int gridLayerIndex = GetlayerIndex(gridLayer);
    //gameObject.layer = gridLayerIndex; // Set the layer of the GameObject to the specified grid layer index
   }

#endif


   public void ClearHexGridMesh()
   {
    CacheComponents();
    if(_meshFilter.sharedMesh!=null)
        {
            if(Application.isPlaying)
            Destroy(_meshFilter.sharedMesh);
            else
                DestroyImmediate(_meshFilter.sharedMesh);
        }
        _meshFilter.sharedMesh = null;
        _meshCollider.sharedMesh = null;

   }

   private int GetlayerIndex(LayerMask gridLayer)// Get the index of the layer specified in the LayerMask
   {
     int layerMaskValue = gridLayer.value; // Get the integer value of the LayerMask
     Debug.Log("LayerMask value: " + layerMaskValue); // Log the LayerMask value for debugging purposes
     for(int i = 0; i<32; i ++)
      {
         if(((1 << i) & layerMaskValue ) != 0) // Check if the ith bit is set in the LayerMask value
         {
            Debug.Log("Layer index: " + i); // Log the layer index for debugging purposes
            return i;
         }
      }
         return 0 ;
   }

   

    
}
