using Unity.VectorGraphics;
using UnityEngine;

public class GridManagement : MonoBehaviour
{

    //Todo calaculate the grid to generate gridmap

    //Adding properties for hex grid , size , prefab

    [field: SerializeField] public int _width { get; set; } //get;set; packaging data 
    [field: SerializeField] public int _height { get; set; }
    [field: SerializeField] public float _hexSize { get; set; }
    [field: SerializeField] public GameObject _hexPrefab { get; set; }
    [field: SerializeField] public HexOrientation Orientation { get; set; }

    //Todo: create hex ,
    //Todo: store hex in array,
    //Todo: methods to change , add , remove titles
    // _> draw Grimos for editor

    public enum HexOrientation 
    {
        FlatTop,
        PointyTop
    }

    private void OnDrawGizmos()
    {
        if (_hexSize <= 0) return;
        
        for (int z = 0; z < _height; z++)
        {
            for (int x = 0; x < _width; x++)
            {
                Vector3 centrePoint = HexMatrixs.Center(_hexSize, x, z, Orientation);
                Vector3[] corners = HexMatrixs.WrapCorners(_hexSize, Orientation);
                for (int s = 0; s < corners.Length; s++)
                {
                    Gizmos.DrawLine
                        (
                          transform.TransformPoint(centrePoint + corners[s % 6]),
                          transform.TransformPoint(centrePoint + corners[(s + 1) % 6])
                        );

                }
            }

        }
    }

}
