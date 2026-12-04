using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GridManagement;

public static class HexMatrixs
{
    public static float OuterRadius(float hexSize)
    {
        return hexSize;
    }
    public static float InnerRadius(float hexSize)
    {
        return hexSize * 0.866025404f ;
    }
    public static Vector3[] WrapCorners(float hexSize, HexOrientation orientation)
    {
        Vector3[] corners = new Vector3[6];//Getting all 6 angles
        for (int i = 0; i < 6; i++)
        {
            corners[i] = SingleCorner(hexSize, orientation, i);
        }
        return corners;

    }
    public static Vector3 SingleCorner(float hexSize, HexOrientation orientation, int index)
    {
        float angle = 60f * index;
        if (orientation == HexOrientation.PointyTop)
        {
            angle += 30f;
        }
        Vector3 _corner = new Vector3(hexSize * Mathf.Cos(angle * Mathf.Deg2Rad), 0f
            , hexSize * Mathf.Sin(angle * Mathf.Deg2Rad));
        return _corner;
    }
    public static Vector3 Center(float _hexSize, int x, int z, HexOrientation orientation)
    {
        Vector3 centrePoint;
        if (orientation == HexOrientation.PointyTop)
        {
            centrePoint.x = (x + z * 0.5f - z / 2) * (InnerRadius(_hexSize) * 2f);
            centrePoint.y = 0f;
            centrePoint.z = z * (OuterRadius(_hexSize) * 1.5f);
        }
        else 
        {
            centrePoint.x = (x) * (OuterRadius(_hexSize) * 1.5f);
            centrePoint.y = 0f;
            centrePoint.z = (z + x * 0.5f - x / 2) * (InnerRadius(_hexSize) * 2f);
        }
        return centrePoint;
    }
    

}
