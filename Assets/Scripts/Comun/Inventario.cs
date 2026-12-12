using System;
using System.Collections.Generic;
using System.Linq;

// Registra piezas únicas y las ordena para el resumen de la partida — Carlos Lema.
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

    // El guardado usa "moneda-" en Túnel y "moneda-puente-" en Puente.
    public static List<string> ResumenPorNivel(List<string> objetos)
    {
        var unicos = objetos.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
        if (unicos.Count == 0)
            return new List<string>();

        int puente = unicos.Count(id => id.StartsWith("moneda-puente-"));
        int estacion = unicos.Count(id => id.StartsWith("ficha-estacion-"));
        int tunel = unicos.Count(id => id.StartsWith("moneda-") && !id.StartsWith("moneda-puente-"));

        return new List<string>
        {
            $"Puente · Monedas {puente} · {(unicos.Contains("puente") ? "Pieza" : "Sin pieza")}",
            $"Estación · Fichas {estacion} · {(unicos.Contains("estacion") ? "Bobina" : "Sin bobina")}",
            $"Túnel · Monedas {tunel} · {(unicos.Contains("lente-del-faro") ? "Lente" : "Sin lente")}"
        };
    }
}
