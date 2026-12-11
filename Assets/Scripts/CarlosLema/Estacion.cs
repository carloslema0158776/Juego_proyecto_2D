using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Controla el recorrido, las monedas y la bobina de la Estación. Autor: Carlos Lema.
public sealed class Estacion : MonoBehaviour
{
    private enum Estado { Explorando, RecogiendoPieza, Derrota, Completada }

    private const float DuracionMoneda = .34f;
    private const float DuracionPieza = .85f;
    private const float AlcanceBobina = 1.15f;
    private const float PausaDeDerrota = 1f;
    private const int VidasIniciales = 3;

    [SerializeField] private Transform explorador;
    [SerializeField] private PiezaEstacion pieza;
    [SerializeField] private string siguienteEscena = "Tunel";
    [SerializeField] private float velocidad = 2.8f;

    [SerializeField] private Sprite reposo;
    [SerializeField] private Sprite pasoUno;
    [SerializeField] private Sprite pasoDos;
    [SerializeField] private Sprite alcanzarMoneda;
    [SerializeField] private Sprite guardarMoneda;
    [SerializeField] private Sprite celebrarPieza;

    [SerializeField] private Trampa[] trampas;
    [SerializeField] private SpriteRenderer[] banderines;
    [SerializeField] private Sprite corazonLleno;
    [SerializeField] private Sprite corazonVacio;

    [SerializeField] private SpriteRenderer[] monedas;
    [SerializeField] private Sprite iconoMoneda;

    private int monedasRecogidas;
    private Vector3 puntoDeReaparicion;
    private SpriteRenderer banderinActivo;
    private float finAnimacion;
    private int maxCorazones = VidasIniciales;
    private float reaparecerEn;
    private SpriteRenderer spriteExplorador;
    private float tiempoCaminar;

    private Inventario inventario = new();
    private Estado estado;
    private Camera camara;
    private int vidasLocales = VidasIniciales;
    private int puntosLocales;
    private string aviso = "WASD o flechas para moverte · E junto a la bobina";
    private Func<int> leerVidas;
    private Action perderVida;
    private Action<int> restaurarVidas;
    private Action<int> sumarPuntos;
    private Action<string> guardar;

    private int Vidas => leerVidas?.Invoke() ?? vidasLocales;
    private bool PuedeReaparecer => leerVidas == null || restaurarVidas != null;

    // El GameManager puede pasar sus propias operaciones al entrar en la escena.
    public void ConectarPartida(Inventario inventarioComun, Func<int> consultarVidas,
        Action quitarVida, Action<int> agregarPuntos, Action<string> guardarAvance, Action<int> llenarVidas = null)
    {
        inventario = inventarioComun;
        leerVidas = consultarVidas;
        perderVida = quitarVida;
        restaurarVidas = llenarVidas;
        maxCorazones = Mathf.Max(maxCorazones, Vidas);
        sumarPuntos = agregarPuntos;
        guardar = guardarAvance;
    }

    private void Start()
    {
        puntoDeReaparicion = explorador.position;
        spriteExplorador = explorador.GetComponent<SpriteRenderer>();
        foreach (Sprite pose in new[] { reposo, pasoUno, pasoDos, alcanzarMoneda, guardarMoneda, celebrarPieza })
            pose.texture.filterMode = FilterMode.Point;
        camara = Camera.main;
        if (camara != null)
            camara.orthographicSize = 6.3f;
        LateUpdate();
    }

    private void Update()
    {
        AnimarMonedas(Time.timeSinceLevelLoad);
        Keyboard teclado = Keyboard.current;
        switch (estado)
        {
            case Estado.Explorando:
                if (teclado == null)
                    return;

                Mover(teclado);
                ActivarPuntoDeControl();
                RevisarTrampas();
                if (estado == Estado.Explorando && teclado.eKey.wasPressedThisFrame
                    && DistanciaCuadrada(pieza.transform) <= AlcanceBobina * AlcanceBobina)
                    RecogerPieza();
                break;
            case Estado.RecogiendoPieza:
                Animar(false, 0f);
                if (Time.time >= finAnimacion)
                    TerminarNivel();
                break;
            case Estado.Derrota:
                Animar(false, 0f);
                if (PuedeReaparecer && Time.time >= reaparecerEn)
                    Reaparecer();
                break;
            case Estado.Completada:
                Animar(false, 0f);
                if (leerVidas == null && teclado?.rKey.wasPressedThisFrame == true)
                    SceneManager.LoadScene(gameObject.scene.name);
                break;
        }
    }

    private void LateUpdate()
    {
        if (camara == null)
            return;

        Vector3 posicion = explorador.position;
        camara.transform.position = new Vector3(posicion.x, posicion.y + 1f, camara.transform.position.z);
    }

    private void Mover(Keyboard teclado)
    {
        float horizontal = (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed ? 1 : 0)
            - (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed ? 1 : 0);
        float vertical = (teclado.wKey.isPressed || teclado.upArrowKey.isPressed ? 1 : 0)
            - (teclado.sKey.isPressed || teclado.downArrowKey.isPressed ? 1 : 0);
        Vector2 direccion = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        Vector2 origen = explorador.position;
        Vector2 avance = direccion * velocidad * Time.deltaTime;
        Vector2 posicion = Avanzar(origen, Vector2.right * avance.x);
        posicion = Avanzar(posicion, Vector2.up * avance.y);
        explorador.position = posicion;
        RecogerMonedas();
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

        return origen + avance.normalized * distancia;
    }

    private void AnimarMonedas(float segundos)
    {
        for (int i = 0; i < monedas.Length; i++)
        {
            SpriteRenderer moneda = monedas[i];
            if (!moneda.enabled)
                continue;

            Vector3 escala = moneda.transform.localScale;
            float giro = Mathf.Abs(Mathf.Cos(segundos * 5.5f + i * .6f));
            escala.x = escala.y * Mathf.Lerp(.18f, 1f, giro);
            moneda.transform.localScale = escala;
        }
    }

    private void RecogerMonedas()
    {
        foreach (SpriteRenderer moneda in monedas)
        {
            if (!moneda.enabled)
                continue;

            if (DistanciaCuadrada(moneda.transform) > .48f * .48f)
                continue;

            moneda.enabled = false;
            monedasRecogidas++;
            finAnimacion = Time.time + DuracionMoneda;
        }
    }

    private void Animar(bool caminando, float horizontal)
    {
        if (horizontal != 0f)
            spriteExplorador.flipX = horizontal < 0f;

        tiempoCaminar = caminando ? tiempoCaminar + Time.deltaTime : 0f;
        float restante = finAnimacion - Time.time;
        if (estado == Estado.RecogiendoPieza)
            spriteExplorador.sprite = restante > DuracionPieza - .30f ? guardarMoneda : celebrarPieza;
        else if (restante > 0f)
            spriteExplorador.sprite = restante > DuracionMoneda * .5f ? alcanzarMoneda : guardarMoneda;
        else if (caminando)
            spriteExplorador.sprite = Mathf.FloorToInt(tiempoCaminar * 9f) % 2 == 0 ? pasoUno : pasoDos;
        else
            spriteExplorador.sprite = reposo;
    }

    private float DistanciaCuadrada(Transform objeto)
    {
        Vector2 distancia = explorador.position - objeto.position;
        return distancia.sqrMagnitude;
    }

    private void ActivarPuntoDeControl()
    {
        foreach (SpriteRenderer banderin in banderines)
        {
            if (banderin == banderinActivo || DistanciaCuadrada(banderin.transform) > 1.7f * 1.7f)
                continue;

            if (banderinActivo != null)
                banderinActivo.color = new Color(.62f, .62f, .62f);

            banderinActivo = banderin;
            banderinActivo.color = Color.white;
            puntoDeReaparicion = banderin.transform.position;
            aviso = "Punto de control activado.";
            return;
        }
    }

    private void RevisarTrampas()
    {
        foreach (Trampa trampa in trampas)
        {
            if (!trampa.Golpea(explorador.position))
                continue;

            if (perderVida != null)
                perderVida();
            else
                vidasLocales--;

            aviso = "Perdiste un corazón. Esquiva los pinchos.";
            if (Vidas <= 0)
            {
                estado = Estado.Derrota;
                reaparecerEn = Time.time + PausaDeDerrota;
                finAnimacion = 0f;
            }
            return;
        }
    }

    private void Reaparecer()
    {
        if (leerVidas == null)
            vidasLocales = VidasIniciales;
        else
            restaurarVidas(maxCorazones);

        explorador.position = puntoDeReaparicion;
        estado = Estado.Explorando;
        aviso = banderinActivo == null
            ? "Regresaste a la entrada con la vida llena."
            : "Regresaste al banderín con la vida llena.";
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
        estado = Estado.RecogiendoPieza;
        finAnimacion = Time.time + DuracionPieza;
        aviso = "¡Bobina recuperada!";
        Animar(false, 0f);
    }

    private void TerminarNivel()
    {
        estado = Estado.Completada;
        finAnimacion = 0f;
        Animar(false, 0f);
        if (!Application.CanStreamedLevelBeLoaded(siguienteEscena))
        {
            aviso = "Bobina recuperada. El túnel se conectará al integrar el proyecto.";
            return;
        }

        guardar?.Invoke(siguienteEscena);
        SceneManager.LoadScene(siguienteEscena);
    }

    private void OnGUI()
    {
        float ancho = Mathf.Max(240, Screen.width - 36);
        var panel = new Rect(18, 14, ancho, 82);
        DibujarFondo(panel, ColorPanel);
        DibujarFondo(new Rect(panel.x, panel.y, 3, panel.height), new Color(.48f, .84f, 1f));

        string instruccion = estado == Estado.Derrota
            ? (PuedeReaparecer ? "Te quedaste sin vidas. Reapareciendo…" : "Te quedaste sin vidas.")
            : aviso;
        string progreso = TextoDeProgreso();

        var titulo = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(30, 19, ancho - 24, 28), "ESTACIÓN SUBTERRÁNEA", titulo);
        GUI.Label(new Rect(30, 47, ancho - 24, 22), progreso);
        GUI.Label(new Rect(30, 68, ancho - 24, 22), instruccion);
        if (leerVidas == null && Screen.width >= 620)
        {
            var datos = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight };
            GUI.Label(new Rect(panel.xMax - 270, 47, 174, 22), $"Puntos {puntosLocales}", datos);
        }

        DibujarCorazones(panel);
        DibujarIcono(iconoMoneda, new Rect(panel.xMax - 79, 47, 22, 22));
        GUI.Label(new Rect(panel.xMax - 52, 47, 40, 22), monedasRecogidas.ToString());
    }

    private string TextoDeProgreso()
    {
        return estado switch
        {
            Estado.Explorando => "Encuentra la bobina al final del túnel",
            Estado.RecogiendoPieza => "Bobina en el inventario",
            Estado.Completada => "Inventario · " + string.Join(", ", inventario.NombresOrdenados())
                + (leerVidas == null ? "   ·   R para volver a jugar" : ""),
            _ => "WASD / Flechas · Mover     E · Interactuar"
        };
    }

    private void DibujarCorazones(Rect panel)
    {
        int vidas = Vidas;
        maxCorazones = Mathf.Max(maxCorazones, vidas);
        const float tamano = 22f;
        const float espacio = 26f;
        for (int i = 0; i < maxCorazones; i++)
        {
            Sprite corazon = i < vidas ? corazonLleno : corazonVacio;
            float x = panel.xMax - 12f - maxCorazones * espacio + i * espacio;
            DibujarIcono(corazon, new Rect(x, 21f, tamano, tamano));
        }
    }

    private static readonly Color ColorPanel = new(.06f, .10f, .16f, .95f);

    private static void DibujarFondo(Rect rectangulo, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rectangulo, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private static void DibujarIcono(Sprite icono, Rect sitio)
    {
        Texture2D textura = icono.texture;
        Rect recorte = icono.textureRect;
        var uv = new Rect(recorte.x / textura.width, recorte.y / textura.height,
            recorte.width / textura.width, recorte.height / textura.height);
        GUI.DrawTextureWithTexCoords(sitio, textura, uv);
    }
}
