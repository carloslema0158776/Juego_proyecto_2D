using UnityEngine;

// Plataforma que sube y baja dentro de un hueco; hay que alinearse con ella para cruzar — Nicolás Pazos.
public sealed class PlataformaVertical : Plataforma
{
    protected override Vector2 Direccion()
    {
        return Vector2.up;
    }

    public override Color ColorPlataforma => new Color32(60, 150, 140, 255);
}
