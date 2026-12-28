using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;


[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer),typeof(MeshCollider))]//[ExecuteInEditMode]
public class HexGridGenerator : MonoBehaviour
{
   [field:SerializeField] public LayerMask gridLayer { get; private set; }
   [field:SerializeField] public GridManagement hexGrid { get; private set; }
   private readonly List<GameObject> _generatedTiles = new List<GameObject>();
   
   
   
   
   private void Awake() //depending on the order of execution of scripts, Awake is called before Start, so we can use it to initialize variables or set up references to other components.
   {
      if(hexGrid == null)
      {
         hexGrid = GetComponentInParent<GridManagement>();         
      }
      if(hexGrid == null)
      {
         Debug.LogError("HexGridGenerator: No GridManagement component found in parent hierarchy.");
      }
   }
   
   public void CreateHexMesh(int width, int height, float hexSize, GridManagement.HexOrientation orientation, LayerMask gridLayer)
   {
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
   
      Mesh mesh = new Mesh();
      mesh.name = "_hexMesh";
      mesh.vertices = vertices;
      mesh.triangles = triangles;
      mesh.RecalculateNormals();
      mesh.RecalculateBounds();
      mesh.Optimize();
      mesh.RecalculateUVDistributionMetrics(); // Custom method to recalculate UV distribution for the mesh

      GetComponent<MeshFilter>().sharedMesh = mesh;
      GetComponent<MeshCollider>().sharedMesh = mesh; // Assign the generated mesh to the Mesh

      int gridLayerIndex = GetlayerIndex(gridLayer);
      gameObject.layer = gridLayerIndex; // Set the layer of the GameObject to the specified grid layer index
   }




   public void ClearHexGridMesh()
   {
    if(GetComponent<MeshFilter>().sharedMesh == null) // Check if the MeshFilter component has a shared mesh assigned
      return;
     GetComponent<MeshFilter>().sharedMesh.Clear();
     GetComponent<MeshCollider>().sharedMesh.Clear(); // Clear the MeshCollider's shared mesh as well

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

    public void CreateHexMesh()
    {
        CreateHexMesh(hexGrid._width, hexGrid._height, hexGrid._hexSize, hexGrid.Orientation, gridLayer);
    }

    public void CreateHexMap()
    {
       if (hexGrid == null)
       {
          hexGrid = GetComponentInParent<GridManagement>();
       }

       if (hexGrid == null)
       {
          Debug.LogError("HexGridGenerator: Cannot generate a map without a GridManagement component.", this);
          return;
       }

       if (hexGrid._width <= 0 || hexGrid._height <= 0 || hexGrid._hexSize <= 0f)
       {
          Debug.LogError("HexGridGenerator: Width, height, and hex size must all be greater than zero.", this);
          return;
       }

       if (hexGrid._hexPrefab == null)
       {
          Debug.LogError("HexGridGenerator: Assign a tile prefab in GridManagement before generating the map.", this);
          return;
       }

       ClearHexMap();

       for (int z = 0; z < hexGrid._height; z++)
       {
          for (int x = 0; x < hexGrid._width; x++)
          {
             Vector3 localPosition = HexMatrixs.Center(hexGrid._hexSize, x, z, hexGrid.Orientation);
             GameObject tileObject = Instantiate(hexGrid._hexPrefab);
             tileObject.transform.SetParent(transform, false);
             tileObject.transform.localPosition = localPosition;
             tileObject.name = $"Hex {x},{z}";

             Tiles tile = tileObject.GetComponent<Tiles>();
             if (tile != null)
             {
                tile.Initialize(new Vector2Int(x, z));
             }

             _generatedTiles.Add(tileObject);
          }
       }
    }

    public void ClearHexMap()
    {
       for (int i = 0; i < _generatedTiles.Count; i++)
       {
          if (_generatedTiles[i] != null)
          {
             Destroy(_generatedTiles[i]);
          }
       }

       _generatedTiles.Clear();
    }
}
