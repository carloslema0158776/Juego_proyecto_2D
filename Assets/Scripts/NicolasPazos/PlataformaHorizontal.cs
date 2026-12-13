using UnityEngine;

// Plataforma que cruza la quebrada de izquierda a derecha — Nicolás Pazos.
public sealed class PlataformaHorizontal : Plataforma
{
    protected override Vector2 Direccion()
    {
        return Vector2.right;
    }

    public override Color ColorPlataforma => new Color32(150, 105, 60, 255);
}
