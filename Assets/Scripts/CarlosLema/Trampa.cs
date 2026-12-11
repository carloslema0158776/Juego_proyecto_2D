using UnityEngine;

// Descuenta un solo golpe por contacto con los pinchos. Responsable: Carlos Lema.
public abstract class Trampa : MonoBehaviour
{
    private const float Alcance = 1f;
    private bool yaGolpeo;

    protected abstract bool HaceDanio { get; }

    public bool Golpea(Vector2 jugador)
    {
        Vector2 distancia = jugador - (Vector2)transform.position;
        if (distancia.sqrMagnitude >= Alcance * Alcance)
            yaGolpeo = false;
        else if (HaceDanio && !yaGolpeo)
        {
            yaGolpeo = true;
            return true;
        }

        return false;
    }
}
