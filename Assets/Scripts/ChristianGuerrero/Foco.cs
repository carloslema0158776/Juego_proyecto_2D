using System.Collections;
using UnityEngine;

// Comparte la detección, los estados y el enfriamiento — Christian Guerrero.
public abstract class Foco : MonoBehaviour
{
    public const float Semiangulo = 26f;
    public const int CapaMuros = 8;

    [SerializeField, Range(1f, 9f)] private float alcance = 6.7f;
    [SerializeField, Min(0.1f)] private float segundosAlerta = 0.38f;
    [SerializeField, Min(0.1f)] private float segundosEnfriamiento = 2f;

    private SpriteRenderer haz;
    private float exposicion;
    private float inicio;
    private float direccion;
    private bool encendido;

    public float Alcance
    {
        get => alcance;
        set => alcance = Mathf.Clamp(value, 1f, 9f);
    }

    public EstadoFoco Estado { get; private set; }

    public void Preparar(SpriteRenderer visual)
    {
        haz = visual;
        inicio = Time.time;
    }

    public bool ActualizarFoco(Vector2 jugador, float delta)
    {
        float tiempo = Time.time - inicio;
        direccion = Direccion(tiempo);
        encendido = EstaEncendido(tiempo);
        bool detectado = false;

        switch (Estado)
        {
            case EstadoFoco.Vigilando:
                if (PuedeVer(jugador))
                {
                    exposicion = 0f;
                    Estado = EstadoFoco.Alerta;
                }
                break;
            case EstadoFoco.Alerta:
                if (!PuedeVer(jugador))
                {
                    Estado = EstadoFoco.Vigilando;
                    break;
                }
                exposicion += delta;
                if (exposicion >= segundosAlerta)
                {
                    StartCoroutine(Enfriar());
                    detectado = true;
                }
                break;
            case EstadoFoco.Enfriamiento:
                break;
        }

        haz.enabled = encendido && Estado != EstadoFoco.Enfriamiento;
        haz.color = Estado == EstadoFoco.Alerta
            ? new Color(1f, 0.24f, 0.16f, 0.77f)
            : new Color(1f, 0.71f, 0.22f, 0.52f);
        haz.transform.localRotation = Quaternion.Euler(0f, 0f, direccion);
        haz.transform.localScale = Vector3.one * Alcance;
        return detectado;
    }

    private bool PuedeVer(Vector2 jugador)
    {
        Vector2 distancia = jugador - (Vector2)transform.position;
        if (!encendido || distancia.sqrMagnitude > Alcance * Alcance)
            return false;

        float angulo = Mathf.Atan2(distancia.y, distancia.x) * Mathf.Rad2Deg;
        if (Mathf.Abs(Mathf.DeltaAngle(direccion, angulo)) > Semiangulo)
            return false;

        return Physics2D.Linecast(transform.position, jugador, 1 << CapaMuros).collider == null;
    }

    private IEnumerator Enfriar()
    {
        Estado = EstadoFoco.Enfriamiento;
        yield return new WaitForSeconds(segundosEnfriamiento);
        Estado = EstadoFoco.Vigilando;
    }

    protected abstract float Direccion(float tiempo);
    protected virtual bool EstaEncendido(float tiempo) => true;
}
