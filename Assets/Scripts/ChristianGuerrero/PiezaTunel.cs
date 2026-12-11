using UnityEngine;

// Representa la última pieza y entrega sus puntos al estado común — Christian Guerrero.
public sealed class PiezaTunel : MonoBehaviour, IRecolectable
{
    public string Id => "lente-del-faro";
    public string Nombre => "Lente del faro";
    public int Puntos => 300;

    public void Recoger(IEstadoPartida estado)
    {
        if (estado != null && !estado.TieneObjeto(Id))
            estado.RegistrarObjeto(Id, Puntos);

        gameObject.SetActive(false);
    }
}
