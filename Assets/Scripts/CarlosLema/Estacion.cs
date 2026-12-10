using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Controla los interruptores, las trampas y la recompensa de la estación. Autor: Carlos Lema.
public sealed class Estacion : MonoBehaviour
{
    private enum Estado
    {
        BuscandoInterruptor,
        CompuertaAbierta,
        RecogiendoPieza,
        Derrota,
        Completada
    }

    private const int UltimoInterruptor = 2;
    private const float DuracionMoneda = .34f;
    private const float DuracionPieza = .85f;

    [SerializeField] private Transform explorador;
    [SerializeField] private Interruptor[] interruptores;
    [SerializeField] private SpriteRenderer[] indicadores;
    [SerializeField] private PiezaEstacion pieza;
    [SerializeField] private string siguienteEscena = "Tunel";
    [SerializeField] private float velocidad = 2.8f;

    [SerializeField] private GameObject compuerta;
    [SerializeField] private GameObject compuertaEnergia;
    [SerializeField] private GameObject compuertaGaleria;
    [SerializeField] private Sprite reposo;
    [SerializeField] private Sprite pasoUno;
    [SerializeField] private Sprite pasoDos;
    [SerializeField] private Sprite alcanzarMoneda;
    [SerializeField] private Sprite guardarMoneda;
    [SerializeField] private Sprite celebrarPieza;

    [SerializeField] private SpriteRenderer[] trampas;
    [SerializeField] private Sprite corazonLleno;
    [SerializeField] private Sprite corazonVacio;

    [SerializeField] private SpriteRenderer[] monedas;
    [SerializeField] private Sprite iconoMoneda;

    private int monedasRecogidas;
    private float finAnimacion;
    private bool[] golpesDeTrampa;
    private int maxCorazones = 3;
    private SpriteRenderer spriteExplorador;
    private float tiempoCaminar;

    private Inventario inventario = new();
    private Estado estado;
    private Camera camara;
    private float finVentana;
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
        golpesDeTrampa = new bool[trampas.Length];
        spriteExplorador = explorador.GetComponent<SpriteRenderer>();
        foreach (Sprite pose in new[] { reposo, pasoUno, pasoDos, alcanzarMoneda, guardarMoneda, celebrarPieza })
            pose.texture.filterMode = FilterMode.Point;
        camara = Camera.main;
        if (camara != null)
        {
            camara.orthographicSize = 6.3f;
            SeguirExplorador();
        }
    }

    private void Update()
    {
        AnimarMonedas(Time.timeSinceLevelLoad);

        if (estado == Estado.RecogiendoPieza)
        {
            Animar(false, 0f);
            if (Time.time >= finAnimacion)
                TerminarNivel();
            return;
        }

        Keyboard teclado = Keyboard.current;
        if (teclado == null)
            return;

        if (estado is Estado.BuscandoInterruptor or Estado.CompuertaAbierta)
        {
            Mover(teclado);
            ActualizarTrampas(Time.timeSinceLevelLoad);
        }

        switch (estado)
        {
            case Estado.BuscandoInterruptor:
                if (teclado.eKey.wasPressedThisFrame)
                    PulsarInterruptor();
                break;
            case Estado.CompuertaAbierta:
                if (!interruptores[UltimoInterruptor].Activo)
                    PerderVentana();
                else if (teclado.eKey.wasPressedThisFrame && Cerca(pieza.transform))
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

    private void LateUpdate()
    {
        if (camara != null)
            SeguirExplorador();
    }

    private void SeguirExplorador()
    {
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
        Vector2 posicion = origen;
        Vector2 avance = direccion * velocidad * Time.deltaTime;
        posicion = Avanzar(posicion, Vector2.right * avance.x);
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

            Vector2 distancia = explorador.position - moneda.transform.position;
            if (distancia.sqrMagnitude > .48f * .48f)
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
        {
            spriteExplorador.sprite = restante > DuracionPieza - .30f ? guardarMoneda : celebrarPieza;
        }
        else if (restante > 0f)
        {
            spriteExplorador.sprite = restante > DuracionMoneda * .5f ? alcanzarMoneda : guardarMoneda;
        }
        else if (caminando)
        {
            bool primerPaso = Mathf.FloorToInt(tiempoCaminar * 9f) % 2 == 0;
            spriteExplorador.sprite = primerPaso ? pasoUno : pasoDos;
        }
        else
        {
            spriteExplorador.sprite = reposo;
        }
    }

    private bool Cerca(Transform objeto)
    {
        return Vector2.Distance(explorador.position, objeto.position) <= 1.15f;
    }

    private void PulsarInterruptor()
    {
        if (!Cerca(interruptores[paso].transform))
        {
            aviso = "Acércate al interruptor indicado y pulsa E.";
            return;
        }

        Interruptor interruptor = interruptores[paso];
        interruptor.Activar();
        indicadores[paso].color = new Color(.42f, 1f, .66f);
        paso++;
        switch (paso)
        {
            case 1:
                compuertaEnergia.SetActive(false);
                aviso = "Energía restaurada. Sigue el ramal oeste.";
                break;
            case 2:
                compuertaGaleria.SetActive(false);
                aviso = "Galería abierta. Cruza el paso superior hacia el este.";
                break;
            case 3:
                finVentana = Time.time + ((InterruptorMomentaneo)interruptor).Segundos;
                compuerta.SetActive(false);
                pieza.gameObject.SetActive(true);
                estado = Estado.CompuertaAbierta;
                aviso = "Avanza por la derecha y recoge la bobina con E.";
                break;
        }
    }

    private void QuitarVida()
    {
        if (perderVida != null)
            perderVida();
        else
            vidasLocales = Mathf.Max(0, vidasLocales - 1);

        if (Vidas <= 0)
            estado = Estado.Derrota;
    }

    private void ActualizarTrampas(float segundos)
    {
        for (int i = 0; i < trampas.Length; i++)
        {
            SpriteRenderer pinchos = trampas[i];
            float fase = Mathf.Repeat(segundos + i * 1.5f, 4.2f);
            bool avisoDeTrampa = fase >= 2.35f;
            bool activa = fase >= 3.1f;
            pinchos.enabled = avisoDeTrampa;
            pinchos.color = activa ? new Color(1f, .30f, .25f) : new Color(1f, .83f, .22f);

            bool dentro = ((Vector2)(explorador.position - pinchos.transform.position)).sqrMagnitude < 1f;
            if (!dentro)
                golpesDeTrampa[i] = false;

            if (dentro && activa && !golpesDeTrampa[i])
            {
                golpesDeTrampa[i] = true;
                QuitarVida();
                aviso = "Los pinchos te quitaron un corazón. Rodéalos o espera a que bajen.";
                if (estado == Estado.Derrota)
                    return;
            }
        }
    }

    private void PerderVentana()
    {
        QuitarVida();

        paso = UltimoInterruptor;
        indicadores[paso].color = Color.white;
        explorador.position = interruptores[paso].transform.position + Vector3.left * 1.4f;
        compuerta.SetActive(true);
        pieza.gameObject.SetActive(false);
        estado = Vidas <= 0 ? Estado.Derrota : Estado.BuscandoInterruptor;
        aviso = "Se cerró la compuerta. Vuelve a probar el interruptor.";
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

        string instruccion = estado == Estado.Derrota
            ? "Te quedaste sin vidas." + (leerVidas == null ? " Pulsa R para reintentar." : "")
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

        DibujarNumerosDeInterruptor();
    }

    private string TextoDeProgreso()
    {
        switch (estado)
        {
            case Estado.BuscandoInterruptor:
                return paso switch
                {
                    0 => "1 / 3   ·   Desciende hasta la sala de energía",
                    1 => "2 / 3   ·   Recorre la galería oeste",
                    _ => "3 / 3   ·   Llega a la sala de bombas"
                };
            case Estado.CompuertaAbierta:
                int segundos = Mathf.CeilToInt(Mathf.Max(0f, finVentana - Time.time));
                return $"Compuerta abierta   ·   {segundos} s";
            case Estado.RecogiendoPieza:
                return "Bobina en el inventario";
            case Estado.Completada:
                return "Inventario · " + string.Join(", ", inventario.NombresOrdenados())
                    + (leerVidas == null ? "   ·   R para volver a jugar" : "");
            default:
                return "WASD / Flechas · Mover     E · Interactuar";
        }
    }

    private void DibujarNumerosDeInterruptor()
    {
        if (camara == null)
            return;

        var numero = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        for (int indice = 0; indice < interruptores.Length; indice++)
        {
            Vector3 marca = camara.WorldToScreenPoint(interruptores[indice].transform.position + Vector3.up * .74f);
            if (marca.x < 0f || marca.x > Screen.width || marca.y < 0f || marca.y > Screen.height - 100f)
                continue;

            var placa = new Rect(marca.x - 12, Screen.height - marca.y - 12, 24, 24);
            GUI.color = new Color(.06f, .10f, .16f, .95f);
            GUI.DrawTexture(placa, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(placa, (indice + 1).ToString(), numero);
        }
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

    private static void DibujarIcono(Sprite icono, Rect sitio)
    {
        Texture2D textura = icono.texture;
        Rect recorte = icono.textureRect;
        var uv = new Rect(recorte.x / textura.width, recorte.y / textura.height,
            recorte.width / textura.width, recorte.height / textura.height);
        GUI.DrawTextureWithTexCoords(sitio, textura, uv);
    }
}
