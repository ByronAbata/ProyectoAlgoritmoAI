using UnityEngine;

public enum TileType { Light, Dark, Mud, Ice, Danger }

[DisallowMultipleComponent]
public class Tile : MonoBehaviour
{
    public int x;
    public int y;
    public TileType type;
    public float speedMultiplier = 1f;

    Renderer rend;
    Material lightMat, darkMat, mudMat, iceMat;

    /// <summary>Inicializa la celda con materiales base y tipo inicial.</summary>
    public void Init(int x, int y, TileType baseType, Renderer r,
                     Material lightMat, Material darkMat, Material mudMat, Material iceMat)
    {
        this.x = x; this.y = y;
        this.rend = r;
        this.lightMat = lightMat;
        this.darkMat = darkMat;
        this.mudMat = mudMat;
        this.iceMat = iceMat;

        SetType(baseType);
    }

    /// <summary>Cambia el tipo visual y el multiplicador de velocidad de la celda.</summary>
    public void SetType(TileType t)
    {
        type = t;
        switch (t)
        {
            case TileType.Light: speedMultiplier = 1f; rend.sharedMaterial = lightMat; break;
            case TileType.Dark: speedMultiplier = 1f; rend.sharedMaterial = darkMat; break;
            case TileType.Mud: speedMultiplier = 0.6f; rend.sharedMaterial = mudMat ? mudMat : darkMat; break;
            case TileType.Ice: speedMultiplier = 1.25f; rend.sharedMaterial = iceMat ? iceMat : lightMat; break;
            case TileType.Danger: speedMultiplier = 1f; rend.sharedMaterial = darkMat; break;
        }
    }
}
