using System;

// Guarda una copia de los datos de la pieza para conservarlos al cambiar de escena — Carlos Lema.
[Serializable]
public sealed class PiezaInventario
{
    public string id;
    public string nombre;
    public int puntos;

    public PiezaInventario(IRecolectable pieza)
    {
        id = pieza.Id;
        nombre = pieza.Nombre;
        puntos = pieza.Puntos;
    }
}
