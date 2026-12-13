using System.Collections;
using UnityEngine;

// Clase base de las plataformas móviles del Puente: va y vuelve con una pausa en cada extremo — Nicolás Pazos.
public abstract class Plataforma : MonoBehaviour
{
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private float pausa = 1f;
    [SerializeField] private float distancia = 4f;

    private EstadoPlataforma estado = EstadoPlataforma.Traslado;
    private Vector2 inicio;
    private float avance;

    public float Velocidad
    {
        get => velocidad;
        set => velocidad = Mathf.Clamp(value, 0.5f, 6f);
    }

    public float Pausa
    {
        get => pausa;
        set => pausa = Mathf.Max(0f, value);
    }

    public float Distancia
    {
        get => distancia;
        set => distancia = Mathf.Clamp(value, 1f, 20f);
    }

    public EstadoPlataforma Estado => estado;
    public float Avance => avance;

    public void RestaurarAvance(float valor)
    {
        avance = Mathf.Clamp(valor, 0, Distancia);
        transform.position = inicio + Direccion() * avance;
    }

    // Cada subclase decide hacia dónde se mueve.
    protected abstract Vector2 Direccion();

    // Color por defecto; cada subclase puede cambiarlo.
    public virtual Color ColorPlataforma => Color.gray;

    public void Configurar(float nuevaDistancia, float nuevaVelocidad, float nuevaPausa)
    {
        Distancia = nuevaDistancia;
        Velocidad = nuevaVelocidad;
        Pausa = nuevaPausa;
        inicio = transform.position;
    }

    // Mueve la plataforma un frame y devuelve cuánto se desplazó, para llevar al jugador encima.
    public Vector2 Mover(float tiempo)
    {
        Vector2 antes = transform.position;

        switch (estado)
        {
            case EstadoPlataforma.Espera:
                // No se mueve: la corrutina Esperar decide cuándo continúa.
                break;

            case EstadoPlataforma.Traslado:
                avance = Mathf.MoveTowards(avance, Distancia, Velocidad * tiempo);
                if (avance >= Distancia)
                    StartCoroutine(Esperar(EstadoPlataforma.Regreso));
                break;

            case EstadoPlataforma.Regreso:
                avance = Mathf.MoveTowards(avance, 0f, Velocidad * tiempo);
                if (avance <= 0f)
                    StartCoroutine(Esperar(EstadoPlataforma.Traslado));
                break;
        }

        transform.position = inicio + Direccion() * avance;
        return (Vector2)transform.position - antes;
    }

    // Corrutina: pausa en el extremo y luego cambia al siguiente estado.
    private IEnumerator Esperar(EstadoPlataforma siguiente)
    {
        estado = EstadoPlataforma.Espera;
        yield return new WaitForSeconds(Pausa);
        estado = siguiente;
    }

    // Indica si un punto (los pies del jugador) está encima de la plataforma.
    public bool Contiene(Vector2 punto)
    {
        Vector2 centro = transform.position;
        Vector2 mitad = transform.localScale / 2f;
        return Mathf.Abs(punto.x - centro.x) <= mitad.x && Mathf.Abs(punto.y - centro.y) <= mitad.y;
    }
}
