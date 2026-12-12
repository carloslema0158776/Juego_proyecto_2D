using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Conserva vidas, puntaje, tiempo y objetos de la partida entre escenas — Nicolás Pazos.
public sealed class GameManager : MonoBehaviour, IEstadoPartida
{
    private const int VidasIniciales = 3;
    private static readonly List<string> EscenasDeJuego = new List<string> { "Puente", "Estacion", "Tunel" };

    private DatosPartida progreso;
    private int vidas;
    private int puntaje;
    private float segundos;
    private readonly List<string> objetos = new List<string>();

    // Eventos: avisan a quien esté suscrito (por ejemplo el HUD) cuando cambia un valor.
    public event Action<int> OnVidasCambiadas;
    public event Action<int> OnPuntajeCambiado;

    // Única instancia del gestor; cualquier escena la usa a través de esta propiedad.
    public static GameManager Instancia { get; private set; }

    public int Vidas
    {
        get => vidas;
        private set
        {
            vidas = Mathf.Max(0, value);
            OnVidasCambiadas?.Invoke(vidas);
        }
    }

    public int Puntaje
    {
        get => puntaje;
        private set
        {
            puntaje = Mathf.Max(0, value);
            OnPuntajeCambiado?.Invoke(puntaje);
        }
    }

    public float Segundos => segundos;

    // Unity llama a este método antes de cargar la primera escena, así el gestor existe en todas.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CrearAlIniciar()
    {
        if (Instancia != null)
            return;

        var objeto = new GameObject("GameManager");
        objeto.AddComponent<GameManager>();
        objeto.AddComponent<HUD>();
    }

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
        NuevaPartida();
    }

    private void Update()
    {
        if (Vidas > 0 && EscenasDeJuego.Contains(SceneManager.GetActiveScene().name))
            segundos += Time.deltaTime;
    }

    public void NuevaPartida()
    {
        progreso = null;
        Vidas = VidasIniciales;
        Puntaje = 0;
        segundos = 0;
        objetos.Clear();
    }

    public void RecuperarVidas()
    {
        Vidas = VidasIniciales;
    }

    public void PerderVida()
    {
        Vidas--;
    }

    public void SumarPuntos(int cantidad)
    {
        if (cantidad > 0)
            Puntaje += cantidad;
    }

    public bool TieneObjeto(string identificador)
    {
        return objetos.Contains(identificador);
    }

    public void RegistrarObjeto(string identificador, int puntos)
    {
        if (TieneObjeto(identificador))
            return;

        objetos.Add(identificador);
        SumarPuntos(puntos);
    }

    // Copia el estado actual para guardarlo en el archivo JSON.
    public DatosPartida Capturar(string nivel)
    {
        return new DatosPartida(nivel, Vidas, Puntaje, segundos, objetos);
    }

    // Repone el estado leído del guardado (botón Continuar) o de una partida nueva (botón Jugar).
    public void Restaurar(DatosPartida datos)
    {
        progreso = datos;
        Vidas = datos.vidas;
        Puntaje = datos.puntaje;
        segundos = datos.segundos;
        objetos.Clear();
        objetos.AddRange(datos.objetos);
    }

    // Solo la escena reanudada recibe la posición guardada.
    public DatosPartida TomarProgreso(string nivel)
    {
        DatosPartida datos = progreso;
        progreso = null;
        return datos != null && datos.nivel == nivel ? datos : null;
    }
}
