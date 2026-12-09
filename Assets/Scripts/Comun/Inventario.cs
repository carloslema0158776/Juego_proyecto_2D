using System;
using System.Collections.Generic;
using System.Linq;

// Registra piezas únicas y las ordena para el resumen de la partida.
[Serializable]
public sealed class Inventario
{
    [UnityEngine.SerializeField] private List<PiezaInventario> piezas = new();

    public bool Agregar(IRecolectable pieza)
    {
        if (piezas.Exists(elemento => elemento.id == pieza.Id))
            return false;

        piezas.Add(new PiezaInventario(pieza));
        return true;
    }

    public List<string> NombresOrdenados()
    {
        return piezas.OrderBy(pieza => pieza.nombre).Select(pieza => pieza.nombre).ToList();
    }
}
