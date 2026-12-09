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

    [SerializeField] private GameObject compuerta;
    [SerializeField] private Sprite reposo;
    [SerializeField] private Sprite pasoUno;
    [SerializeField] private Sprite pasoDos;

    private SpriteRenderer spriteExplorador;
    private float tiempoCaminar;

    private readonly int[][] secuencias = { new[] { 0, 1, 2 }, new[] { 2, 1, 0 }, new[] { 1, 0, 2 } };
    private Inventario inventario = new();
    private Estado estado;
    private int ronda;
    private int paso;
    private int vidasLocales = 3;
    private int puntosLocales;
    private string aviso = "WASD o flechas para moverte · E junto al interruptor";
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
        spriteExplorador = explorador.GetComponent<SpriteRenderer>();
        reposo.texture.filterMode = FilterMode.Point;
        pasoUno.texture.filterMode = FilterMode.Point;
        pasoDos.texture.filterMode = FilterMode.Point;
        Camera camara = Camera.main;
        if (camara != null)
            camara.orthographicSize = Mathf.Max(9.7f, 14.3f / camara.aspect);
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
                Animar(false, 0f);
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
        Vector2 direccion = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        Vector2 origen = explorador.position;
        Vector2 posicion = origen;
        Vector2 avance = direccion * velocidad * Time.deltaTime;
        posicion = Avanzar(posicion, Vector2.right * avance.x);
        posicion = Avanzar(posicion, Vector2.up * avance.y);
        explorador.position = posicion;
        Animar((posicion - origen).sqrMagnitude > 0.000001f, horizontal);
    }

    private Vector2 Avanzar(Vector2 origen, Vector2 avance)
    {
        float distancia = avance.magnitude;
        if (distancia == 0f)
            return origen;

        RaycastHit2D contacto = Physics2D.CircleCast(origen, .26f, avance / distancia, distancia);
        if (contacto.collider != null)
            distancia = Mathf.Max(0f, contacto.distance - .015f);

        Vector2 destino = origen + avance.normalized * distancia;
        destino.y = Mathf.Max(-7.12f, destino.y);
        return destino;
    }

    private void Animar(bool caminando, float horizontal)
    {
        if (horizontal != 0f)
            spriteExplorador.flipX = horizontal < 0f;

        tiempoCaminar = caminando ? tiempoCaminar + Time.deltaTime : 0f;
        spriteExplorador.sprite = !caminando ? reposo
            : Mathf.FloorToInt(tiempoCaminar * 9f) % 2 == 0 ? pasoUno : pasoDos;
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
            indicadores[indice].color = new Color(.42f, 1f, .66f);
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
                    compuerta.SetActive(false);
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
        float ancho = Mathf.Max(240, Screen.width - 36);
        var panel = new Rect(18, 14, ancho, 82);
        GUI.color = new Color(.06f, .10f, .16f, .95f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = new Color(.48f, .84f, 1f);
        GUI.DrawTexture(new Rect(panel.x, panel.y, 3, panel.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        string instruccion = aviso;
        string progreso = "WASD / Flechas · Mover     E · Interactuar";
        if (estado == Estado.Esperando || estado == Estado.SecuenciaEnCurso)
        {
            int[] orden = secuencias[ronda];
            progreso = $"Circuito {ronda + 1}/{secuencias.Length}   ·   {orden[0] + 1} → {orden[1] + 1} → {orden[2] + 1}   ·   Paso {paso}/3";
        }
        else if (estado == Estado.Derrota)
        {
            instruccion = leerVidas == null ? "Te quedaste sin vidas. Pulsa R para reintentar." : "Te quedaste sin vidas.";
        }
        else if (estado == Estado.Completada)
        {
            progreso = "Inventario · " + string.Join(", ", inventario.NombresOrdenados());
            if (leerVidas == null)
                progreso += "   ·   R para volver a jugar";
        }

        var titulo = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(30, 19, ancho - 24, 28), "ESTACIÓN SUBTERRÁNEA", titulo);
        GUI.Label(new Rect(30, 47, ancho - 24, 22), progreso);
        GUI.Label(new Rect(30, 68, ancho - 24, 22), instruccion);
        if (leerVidas == null && Screen.width >= 620)
        {
            var datos = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight };
            GUI.Label(new Rect(panel.xMax - 190, 20, 176, 26), $"Vidas {Vidas}   ·   Puntos {puntosLocales}", datos);
        }

        Camera camara = Camera.main;
        if (camara == null)
            return;

        var numero = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        for (int indice = 0; indice < interruptores.Length; indice++)
        {
            Vector3 marca = camara.WorldToScreenPoint(interruptores[indice].transform.position + Vector3.up * .74f);
            var placa = new Rect(marca.x - 12, Screen.height - marca.y - 12, 24, 24);
            GUI.color = new Color(.06f, .10f, .16f, .95f);
            GUI.DrawTexture(placa, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(placa, (indice + 1).ToString(), numero);
        }
    }
}
