using UnityEngine;

// Desplaza un foco entre dos extremos y emite un pulso de motor — Christian Guerrero.
public sealed class DronTunel : MonoBehaviour
{
    private Vector3 origen;
    private float siguientePulso;

    private void Awake() => origen = transform.position;

    public void Patrullar(Vector2 jugador, AudioFaro audio)
    {
        transform.position = origen + Vector3.right * (2.6f * Mathf.Sin(Time.time * 0.85f + origen.y));
        float distancia = Vector2.Distance(transform.position, jugador);
        if (distancia < 9 && Time.time >= siguientePulso)
        {
            audio.Motor(0.34f * (1f - distancia / 9f));
            siguientePulso = Time.time + 0.44f;
        }
    }
}
