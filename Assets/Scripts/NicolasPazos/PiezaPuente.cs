using UnityEngine;

// Primera pieza del faro; se registra en el inventario común al recogerla — Nicolás Pazos.
public sealed class PiezaPuente : MonoBehaviour, IRecolectable
{
    public string Id => "puente";
    public string Nombre => "Pieza del puente";
    public int Puntos => 100;
}
