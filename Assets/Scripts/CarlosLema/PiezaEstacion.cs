using UnityEngine;

// Identifica la pieza que se desbloquea al resolver la estación — Carlos Lema.
public sealed class PiezaEstacion : MonoBehaviour, IRecolectable
{
    public string Id => "estacion";
    public string Nombre => "Bobina de la estación";
    public int Puntos => 100;
}
