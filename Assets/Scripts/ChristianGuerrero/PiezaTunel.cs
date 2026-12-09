using UnityEngine;

// Representa la última pieza y entrega sus puntos al estado común — Christian Guerrero.
public sealed class PiezaTunel : MonoBehaviour
{
    public const string Id = "lente-del-faro";
    public const int Puntos = 300;

    public void Recoger(IEstadoPartida estado)
    {
        if (estado != null && !estado.TieneObjeto(Id))
            estado.RegistrarObjeto(Id, Puntos);

        gameObject.SetActive(false);
    }
}
