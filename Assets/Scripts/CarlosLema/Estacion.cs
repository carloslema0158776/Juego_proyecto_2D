using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Controla el recorrido, las secuencias y la recompensa de la estación.
public sealed class Estacion : MonoBehaviour
{
    private enum Estado { Esperando, SecuenciaEnCurso, Resuelta, Derrota, Completada }

    [SerializeField] private Transform explorador;
    [SerializeField] private Interruptor[] interruptores;
    [SerializeField] private SpriteRenderer[] indicadores;
    [SerializeField] private PiezaEstacion pieza;
    [SerializeField] private string siguienteEscena = "Tunel";
    [SerializeField] private float velocidad = 2.8f;

    private readonly int[][] secuencias = { new[] { 0, 1, 2 }, new[] { 2, 1, 0 }, new[] { 1, 0, 2 } };
    private Inventario inventario = new();
    private Estado estado;
    private int ronda;
    private int paso;
    private int vidasLocales = 3;
    private int puntosLocales;
    private string aviso = "";
    private Func<int> leerVidas;
    private Action perderVida;
    private Action<int> sumarPuntos;
    private Action<string> guardar;

    private int Vidas => leerVidas?.Invoke() ?? vidasLocales;

    // El GameManager puede pasar sus propias operaciones al entrar en la escena.
    public void ConectarPartida(Inventario inventarioComun, Func<int> consultarVidas,
        Action quitarVida, Action<int> agregarPuntos, Action<string> guardarAvance)
    {
        inventario = inventarioComun;
        leerVidas = consultarVidas;
        perderVida = quitarVida;
        sumarPuntos = agregarPuntos;
        guardar = guardarAvance;
    }

    private void Start()
    {
        Camera camara = Camera.main;
        if (camara != null)
            camara.orthographicSize = Mathf.Max(5f, 8f / camara.aspect);
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
            return;

        switch (estado)
        {
            case Estado.Esperando:
            case Estado.SecuenciaEnCurso:
                Mover(teclado);
                if (paso > 0 && !interruptores[secuencias[ronda][paso - 1]].Activo)
                    Fallar("Se agotó el tiempo del interruptor central.");
                else if (teclado.eKey.wasPressedThisFrame)
                    PulsarInterruptor();
                break;
            case Estado.Resuelta:
                Mover(teclado);
                if (teclado.eKey.wasPressedThisFrame && Cerca(pieza.transform))
                    RecogerPieza();
                break;
            case Estado.Derrota:
            case Estado.Completada:
                if (leerVidas == null && teclado.rKey.wasPressedThisFrame)
                    SceneManager.LoadScene(gameObject.scene.name);
                break;
        }
    }

    private void Mover(Keyboard teclado)
    {
        float horizontal = (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed ? 1 : 0)
            - (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed ? 1 : 0);
        float vertical = (teclado.wKey.isPressed || teclado.upArrowKey.isPressed ? 1 : 0)
            - (teclado.sKey.isPressed || teclado.downArrowKey.isPressed ? 1 : 0);
        Vector3 direccion = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        Vector3 posicion = explorador.position + direccion * velocidad * Time.deltaTime;
        posicion.x = Mathf.Clamp(posicion.x, -7f, 7f);
        posicion.y = Mathf.Clamp(posicion.y, -3.65f, 2.5f);
        explorador.position = posicion;
    }

    private bool Cerca(Transform objeto)
    {
        return Vector2.Distance(explorador.position, objeto.position) <= 1.15f;
    }

    private void PulsarInterruptor()
    {
        for (int indice = 0; indice < interruptores.Length; indice++)
        {
            if (!Cerca(interruptores[indice].transform))
                continue;

            if (indice != secuencias[ronda][paso])
            {
                Fallar("Orden incorrecto. Repite la secuencia.");
                return;
            }

            interruptores[indice].Activar();
            indicadores[indice].color = Color.green;
            paso++;
            estado = Estado.SecuenciaEnCurso;
            aviso = "Interruptor " + (indice + 1) + " activado.";

            if (paso == secuencias[ronda].Length)
            {
                ronda++;
                ReiniciarInterruptores();
                if (ronda == secuencias.Length)
                {
                    estado = Estado.Resuelta;
                    pieza.gameObject.SetActive(true);
                    aviso = "Cámara abierta. Recoge la bobina.";
                }
                else
                {
                    estado = Estado.Esperando;
                    aviso = "Secuencia completada. Sigue con la próxima.";
                }
            }

            return;
        }

        aviso = "Acércate a un interruptor para activarlo.";
    }

    private void Fallar(string mensaje)
    {
        if (perderVida != null)
            perderVida();
        else
            vidasLocales--;

        ReiniciarInterruptores();
        estado = Vidas <= 0 ? Estado.Derrota : Estado.Esperando;
        aviso = mensaje;
    }

    private void ReiniciarInterruptores()
    {
        paso = 0;
        for (int indice = 0; indice < interruptores.Length; indice++)
        {
            interruptores[indice].Reiniciar();
            indicadores[indice].color = Color.white;
        }
    }

    private void RecogerPieza()
    {
        if (inventario.Agregar(pieza))
        {
            if (sumarPuntos != null)
                sumarPuntos(pieza.Puntos);
            else
                puntosLocales += pieza.Puntos;
        }

        pieza.gameObject.SetActive(false);
        estado = Estado.Completada;
        if (Application.CanStreamedLevelBeLoaded(siguienteEscena))
        {
            guardar?.Invoke(siguienteEscena);
            SceneManager.LoadScene(siguienteEscena);
        }
        else
        {
            aviso = "Bobina recuperada. El túnel se conectará al integrar el proyecto.";
        }
    }

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(16, 12, Mathf.Max(280, Screen.width - 32), 115), GUI.skin.box);
        GUILayout.Label("ESTACIÓN  |  WASD o flechas para moverte  |  E para interactuar");
        if (estado == Estado.Esperando || estado == Estado.SecuenciaEnCurso)
        {
            int[] orden = secuencias[ronda];
            GUILayout.Label($"Secuencia {ronda + 1}/{secuencias.Length}   Orden {orden[0] + 1} → {orden[1] + 1} → {orden[2] + 1}   Paso {paso}/3");
        }
        if (leerVidas == null)
            GUILayout.Label($"Vidas {Vidas}   Puntos {puntosLocales}" + (estado == Estado.Derrota || estado == Estado.Completada ? "   R para reiniciar" : ""));
        GUILayout.Label(estado == Estado.Derrota ? "Derrota. Se agotaron las vidas." : aviso);
        GUILayout.EndArea();

        if (estado == Estado.Completada)
            GUI.Label(new Rect(16, 132, Screen.width - 32, 24), "Inventario: " + string.Join(", ", inventario.NombresOrdenados()));

        Camera camara = Camera.main;
        if (camara == null)
            return;

        for (int indice = 0; indice < interruptores.Length; indice++)
        {
            Vector3 marca = camara.WorldToScreenPoint(interruptores[indice].transform.position + Vector3.up * 0.65f);
            GUI.Label(new Rect(marca.x - 6, Screen.height - marca.y, 30, 22), (indice + 1).ToString());
        }
    }
}
