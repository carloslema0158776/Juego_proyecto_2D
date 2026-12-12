using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Coordina el nivel del Puente: construye la quebrada, mueve al explorador y controla caídas y final — Nicolás Pazos.
public sealed class NivelPuente : MonoBehaviour
{
    private const float LimiteVertical = 2.7f;
    private const float AltoCamino = 6f;
    private const int PuntosPorMoneda = 10;

    private static readonly Color ColorAbismo = new Color32(14, 22, 38, 255);
    private static readonly Color ColorRoca = new Color32(92, 84, 72, 255);
    private static readonly Color ColorPared = new Color32(52, 48, 44, 255);
    private static readonly Color ColorBandera = new Color32(75, 240, 208, 255);
    private static readonly Color ColorDorado = new Color32(255, 211, 96, 255);

    [SerializeField] private Texture2D explorador = null;
    [SerializeField] private Texture2D exploradorPaso = null;
    [SerializeField] private Material materialSinLuz = null;
    [SerializeField] private float velocidad = 3.5f;
    [SerializeField] private string siguienteEscena = "Estacion";
    [SerializeField] private string escenaMenu = "MenuPrincipal";

    private readonly List<Rect> islas = new List<Rect>();
    private readonly List<Plataforma> plataformas = new List<Plataforma>();
    private readonly List<GameObject> monedas = new List<GameObject>();
    private readonly List<Vector2> puntosDeControl = new List<Vector2>();

    private GameManager gestor;
    private GuardadoNivel guardado;
    private AudioFaro audioFaro;
    private Camera camara;
    private Sprite cuadrado;
    private Sprite quieto;
    private Sprite caminando;
    private Transform jugador;
    private SpriteRenderer aspectoJugador;
    private Vector3 escalaJugador = new Vector3(0.8f, 0.8f, 1f);
    private PiezaPuente pieza;
    private Vector2 puntoActual;
    private float finDelCamino;
    private bool cayendo;
    private bool completado;
    private string aviso = "";

    private bool Derrota => gestor.Vidas <= 0;

    private void Start()
    {
        gestor = GameManager.Instancia;
        audioFaro = gameObject.AddComponent<AudioFaro>();
        audioFaro.Ambiente(new float[] { 1f, 1.2f, 1.5f, 1.2f }, 0.9f);

        cuadrado = CrearSprite(Texture2D.whiteTexture);
        quieto = explorador != null ? CrearSprite(explorador) : cuadrado;
        caminando = exploradorPaso != null ? CrearSprite(exploradorPaso) : quieto;

        CrearCamara();
        ConstruirNivel();
        CrearJugador();
        guardado = gameObject.AddComponent<GuardadoNivel>();
        guardado.PrepararPosicion = GuardarPlataforma;
        DatosPartida datos = guardado.Iniciar(jugador);
        puntoActual = puntosDeControl[Mathf.Clamp(guardado.PuntoControl, 0, puntosDeControl.Count - 1)];
        if (datos != null && datos.plataforma > 0 && datos.plataforma <= plataformas.Count)
            plataformas[datos.plataforma - 1].RestaurarAvance(datos.avancePlataforma);
        if (!EstaSobreSuelo(jugador.position))
            jugador.position = puntoActual;
        foreach (GameObject moneda in monedas)
            moneda.SetActive(!gestor.TieneObjeto(moneda.name));
        aviso = "WASD o flechas. Súbete a las plataformas para cruzar la quebrada.";
    }

    private void GuardarPlataforma(DatosPartida datos)
    {
        if (cayendo)
        {
            datos.x = puntoActual.x;
            datos.y = puntoActual.y;
            return;
        }
        for (int i = 0; i < plataformas.Count; i++)
        {
            if (!plataformas[i].Contiene(jugador.position))
                continue;
            datos.plataforma = i + 1;
            datos.avancePlataforma = plataformas[i].Avance;
            break;
        }
    }

    // ---------- Construcción del nivel ----------

    private void ConstruirNivel()
    {
        float x = 0f;
        x = Isla(x, 6f, true);
        x = HuecoHorizontal(x, 5f, 0f, 1.6f);
        x = Isla(x, 3f, false);
        x = HuecoVertical(x, 3f, 1.4f);
        x = Isla(x, 3f, true);
        x = HuecoHorizontal(x, 6f, 1.8f, 2f);
        x = Isla(x, 2.5f, false);
        x = HuecoVertical(x, 3f, 1.8f);
        x = Isla(x, 2.5f, false);
        x = HuecoVertical(x, 3f, 2.2f);
        x = Isla(x, 3f, true);
        x = HuecoHorizontal(x, 7f, -1.8f, 2.4f);
        x = Isla(x, 2.5f, false);
        x = HuecoHorizontal(x, 6f, 1.5f, 2.6f);
        x = Isla(x, 2.5f, false);
        x = HuecoVertical(x, 3f, 2.6f);
        x = Isla(x, 3f, true);
        x = HuecoVertical(x, 3f, 2.8f);
        x = Isla(x, 2f, false);
        x = HuecoHorizontal(x, 8f, 0f, 3f);
        x = Isla(x, 8f, false);
        finDelCamino = x;

        // Paredes de la quebrada arriba y abajo del camino.
        Figura("Pared norte", new Vector2(x / 2f, AltoCamino / 2f + 1f), new Vector2(x + 20f, 2f), ColorPared, -6);
        Figura("Pared sur", new Vector2(x / 2f, -AltoCamino / 2f - 1f), new Vector2(x + 20f, 2f), ColorPared, -6);

        SpriteRenderer dibujoPieza = Figura("Pieza del puente", new Vector2(x - 3f, 0f), new Vector2(0.8f, 0.8f), ColorDorado, 3);
        dibujoPieza.transform.rotation = Quaternion.Euler(0, 0, 45);
        pieza = dibujoPieza.gameObject.AddComponent<PiezaPuente>();
    }

    // Crea una isla de roca y devuelve la x donde termina.
    private float Isla(float x, float ancho, bool conPuntoDeControl)
    {
        islas.Add(new Rect(x, -AltoCamino / 2f, ancho, AltoCamino));
        Figura("Isla", new Vector2(x + ancho / 2f, 0f), new Vector2(ancho, AltoCamino), ColorRoca, -5);

        if (conPuntoDeControl)
        {
            Vector2 punto = new Vector2(x + ancho / 2f, 0f);
            puntosDeControl.Add(punto);
            Figura("Bandera", punto + new Vector2(0f, 2.2f), new Vector2(0.3f, 0.8f), ColorBandera, -4);
        }

        return x + ancho;
    }

    // Hueco que se cruza con una plataforma que va de un lado al otro.
    private float HuecoHorizontal(float x, float ancho, float y, float velocidadPlataforma)
    {
        SpriteRenderer dibujo = Figura("Plataforma horizontal", new Vector2(x + 1f, y), new Vector2(2f, 2f), Color.white, 0);
        Plataforma plataforma = dibujo.gameObject.AddComponent<PlataformaHorizontal>();
        PrepararPlataforma(plataforma, ancho - 2f, velocidadPlataforma);
        CrearMoneda(new Vector2(x + ancho / 2f, y));
        return x + ancho;
    }

    // Hueco que se cruza con una plataforma que sube y baja: hay que alinearse con ella.
    private float HuecoVertical(float x, float ancho, float velocidadPlataforma)
    {
        SpriteRenderer dibujo = Figura("Plataforma vertical", new Vector2(x + ancho / 2f, -2f), new Vector2(ancho, 2f), Color.white, 0);
        Plataforma plataforma = dibujo.gameObject.AddComponent<PlataformaVertical>();
        PrepararPlataforma(plataforma, 4f, velocidadPlataforma);
        CrearMoneda(new Vector2(x + ancho / 2f, 2f));
        return x + ancho;
    }

    // Recibe el tipo base Plataforma: sirve igual para la horizontal y la vertical.
    private void PrepararPlataforma(Plataforma plataforma, float distancia, float velocidadPlataforma)
    {
        plataforma.Configurar(distancia, velocidadPlataforma, 1f);
        plataforma.GetComponent<SpriteRenderer>().color = plataforma.ColorPlataforma;
        plataformas.Add(plataforma);
    }

    private void CrearMoneda(Vector2 posicion)
    {
        SpriteRenderer moneda = Figura($"moneda-puente-{monedas.Count + 1}", posicion, new Vector2(0.4f, 0.4f), ColorDorado, 2);
        moneda.transform.rotation = Quaternion.Euler(0, 0, 45);
        monedas.Add(moneda.gameObject);
    }

    private void CrearJugador()
    {
        puntoActual = puntosDeControl[0];
        aspectoJugador = Figura("Explorador", puntoActual, Vector2.one, Color.white, 10, quieto);
        jugador = aspectoJugador.transform;
        jugador.localScale = escalaJugador;
    }

    private void CrearCamara()
    {
        var objetoCamara = new GameObject("Cámara del puente", typeof(Camera), typeof(AudioListener));
        objetoCamara.transform.SetParent(transform);
        camara = objetoCamara.GetComponent<Camera>();
        camara.tag = "MainCamera";
        camara.orthographic = true;
        camara.orthographicSize = 4.5f;
        camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = ColorAbismo;
    }

    // ---------- Juego ----------

    private void Update()
    {
        MoverPlataformas();
        if (cayendo || completado || Derrota)
            return;

        MoverJugador();
        RecogerMonedas();
        ActivarPuntoDeControl();

        if (!EstaSobreSuelo(jugador.position))
            StartCoroutine(Caer());
        else if (Vector2.Distance(jugador.position, pieza.transform.position) < 0.9f)
            StartCoroutine(TerminarNivel());
    }

    private void LateUpdate()
    {
        if (jugador != null)
            camara.transform.position = new Vector3(jugador.position.x, 0f, -10f);
    }

    // Mueve todas las plataformas y arrastra al jugador si está parado encima de una.
    private void MoverPlataformas()
    {
        foreach (Plataforma plataforma in plataformas)
        {
            bool llevaAlJugador = !cayendo && plataforma.Contiene(jugador.position);
            Vector2 desplazamiento = plataforma.Mover(Time.deltaTime);
            if (llevaAlJugador)
                jugador.position += (Vector3)desplazamiento;
        }
    }

    private void MoverJugador()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
            return;

        Vector2 direccion = Vector2.zero;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) direccion.x += 1;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) direccion.x -= 1;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) direccion.y += 1;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) direccion.y -= 1;
        direccion = direccion.normalized;

        Vector3 posicion = jugador.position + (Vector3)(direccion * velocidad * Time.deltaTime);
        posicion.x = Mathf.Clamp(posicion.x, 0.3f, finDelCamino - 0.3f);
        posicion.y = Mathf.Clamp(posicion.y, -LimiteVertical, LimiteVertical);
        jugador.position = posicion;

        if (direccion.x != 0)
            aspectoJugador.flipX = direccion.x < 0;
        bool paso = direccion != Vector2.zero && (int)(Time.time * 8) % 2 == 0;
        aspectoJugador.sprite = paso ? caminando : quieto;
    }

    // El jugador está a salvo si pisa una isla o una plataforma.
    private bool EstaSobreSuelo(Vector2 posicion)
    {
        foreach (Rect isla in islas)
            if (isla.Contains(posicion))
                return true;

        foreach (Plataforma plataforma in plataformas)
            if (plataforma.Contiene(posicion))
                return true;

        return false;
    }

    private void RecogerMonedas()
    {
        foreach (GameObject moneda in monedas)
        {
            if (moneda.activeSelf && Vector2.Distance(jugador.position, moneda.transform.position) < 0.6f)
            {
                moneda.SetActive(false);
                gestor.RegistrarObjeto(moneda.name, PuntosPorMoneda);
                guardado.Guardar();
                audioFaro.Moneda();
            }
        }
    }

    // Al pasar por el centro de una isla con bandera, ese punto pasa a ser el de reaparición.
    private void ActivarPuntoDeControl()
    {
        foreach (Vector2 punto in puntosDeControl)
        {
            if (punto.x > puntoActual.x && jugador.position.x >= punto.x)
            {
                puntoActual = punto;
                guardado.PuntoControl = puntosDeControl.IndexOf(punto);
                guardado.Guardar();
                aviso = "Punto de control activado.";
            }
        }
    }

    // Corrutina: el explorador se encoge al caer, pierde una vida y reaparece en el último punto de control.
    private IEnumerator Caer()
    {
        cayendo = true;
        audioFaro.Alarma();

        for (float t = 0f; t < 0.6f; t += Time.deltaTime)
        {
            jugador.localScale = escalaJugador * (1f - t / 0.6f);
            yield return null;
        }

        gestor.PerderVida();
        if (Derrota)
            yield break;

        jugador.position = puntoActual;
        jugador.localScale = escalaJugador;
        aviso = "Caíste a la quebrada. Perdiste una vida.";
        cayendo = false;
        guardado.Guardar();
    }

    // Corrutina: registra la pieza, guarda el avance y abre la Estación.
    private IEnumerator TerminarNivel()
    {
        completado = true;
        gestor.RegistrarObjeto(pieza.Id, pieza.Puntos);
        pieza.gameObject.SetActive(false);
        guardado.MarcarVictoria(siguienteEscena);
        audioFaro.Moneda();
        aviso = "¡Pieza del puente recuperada! Rumbo a la Estación...";

        yield return new WaitForSeconds(2f);

        guardado.Avanzar();
    }

    // ---------- Interfaz ----------

    private void OnGUI()
    {
        Panel(new Rect(20, 18, 390, 80));
        Texto(new Rect(35, 27, 370, 32), "PUENTE DE LA QUEBRADA", 24, ColorDorado);
        Texto(new Rect(35, 60, 370, 24), "Recoge la pieza dorada al final del puente", 16, Color.white);

        Panel(new Rect(20, Screen.height - 64, Screen.width - 40, 46));
        Texto(new Rect(35, Screen.height - 56, Screen.width - 70, 30), aviso, 18, Color.white);

        if (!Derrota)
            return;

        float x = Screen.width / 2f - 200;
        float y = Screen.height / 2f - 100;
        Panel(new Rect(x, y, 400, 200));
        Texto(new Rect(x + 25, y + 20, 350, 42), "Sin vidas", 34, Color.white);
        Texto(new Rect(x + 25, y + 70, 350, 30), "Caíste demasiadas veces en la quebrada.", 17, Color.white);

        if (GUI.Button(new Rect(x + 25, y + 130, 160, 44), "Reintentar"))
        {
            gestor.NuevaPartida();
            SceneManager.LoadScene(gameObject.scene.name);
        }

        if (GUI.Button(new Rect(x + 215, y + 130, 160, 44), "Volver al menú"))
            SceneManager.LoadScene(escenaMenu);
    }

    // ---------- Ayudantes de dibujo ----------

    private SpriteRenderer Figura(string nombre, Vector2 posicion, Vector2 tamano, Color color, int orden, Sprite sprite = null)
    {
        var figura = new GameObject(nombre);
        figura.transform.SetParent(transform);
        figura.transform.position = posicion;
        figura.transform.localScale = new Vector3(tamano.x, tamano.y, 1f);

        SpriteRenderer dibujo = figura.AddComponent<SpriteRenderer>();
        dibujo.sprite = sprite != null ? sprite : cuadrado;
        if (materialSinLuz != null)
            dibujo.sharedMaterial = materialSinLuz;
        dibujo.color = color;
        dibujo.sortingOrder = orden;
        return dibujo;
    }

    private static Sprite CrearSprite(Texture2D textura)
    {
        return Sprite.Create(textura, new Rect(0, 0, textura.width, textura.height),
            new Vector2(0.5f, 0.5f), textura.width);
    }

    private static void Panel(Rect zona)
    {
        GUI.color = new Color(0.035f, 0.07f, 0.12f, 0.95f);
        GUI.DrawTexture(zona, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private static void Texto(Rect zona, string texto, int tamano, Color color)
    {
        var estilo = new GUIStyle(GUI.skin.label) { fontSize = tamano };
        estilo.normal.textColor = color;
        GUI.Label(zona, texto, estilo);
    }
}
