using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Coordina el movimiento, los refugios y el final de la escena — Christian Guerrero.
[RequireComponent(typeof(MapaTunel))]
public sealed class NivelTunel : MonoBehaviour
{
    [SerializeField, Min(1f)] private float velocidad = 4.55f;
    [SerializeField] private string escenaFinal = "Final";
    [SerializeField] private string escenaMenu = "MenuPrincipal";
    [SerializeField, Min(1)] private int vidasDePractica = 3;

    private AudioFaro audioFaro;
    private float siguientePaso;
    private MapaTunel mapa;
    private IEstadoPartida partida;
    private Vector2 movimiento;
    private int refugioActual;
    private bool guardarAvance;
    private float reaparicion;
    private float tiempo;
    private float hastaAviso;
    private string aviso = "";
    private int monedas;
    private bool recogida;
    private bool completado;
    private bool Derrota => Vidas <= 0;
    private int Vidas => partida.Vidas;
    private int Puntaje => partida.Puntaje;

    private void Start()
    {
        partida = PartidaDemostracion.Obtener(gameObject.scene.name, vidasDePractica);
        mapa = GetComponent<MapaTunel>();
        mapa.Construir();
        audioFaro = gameObject.AddComponent<AudioFaro>();
        audioFaro.Ambiente(new float[] { 0.5f, 0.75f, 0.6f, 0.67f }, 1.15f);
        DatosPartida inicial = partida.Capturar(gameObject.scene.name);
        refugioActual = Mathf.Clamp(inicial.refugioTunel, 0, mapa.Refugios.Length - 1);
        mapa.Jugador.position = mapa.Refugios[refugioActual];
        recogida = partida.TieneObjeto(mapa.Pieza.Id);
        mapa.Pieza.gameObject.SetActive(!recogida);
        foreach (MonedaTunel moneda in mapa.Monedas)
            if (partida.TieneObjeto(moneda.Id))
            {
                moneda.gameObject.SetActive(false);
                monedas++;
            }
        MoverCamara();
    }

    private void Update()
    {
        movimiento = Vector2.zero;
        if (Derrota || completado)
            return;

        tiempo += Time.deltaTime;
        LeerMovimiento();
        RevisarRefugio();
        if (movimiento != Vector2.zero && mapa.Jugador.linearVelocity.sqrMagnitude > 0.2f && Time.time >= siguientePaso)
        {
            audioFaro.Paso();
            siguientePaso = Time.time + 0.33f;
        }

        foreach (DronTunel dron in mapa.Drones)
            dron.Patrullar(mapa.Jugador.position, audioFaro);

        foreach (Foco foco in mapa.Focos)
        {
            // Durante la reaparición solo se actualiza la animación de los focos.
            Vector2 objetivo = Time.time < reaparicion ? new Vector2(-100, -100) : mapa.Jugador.position;
            if (foco.ActualizarFoco(objetivo, Time.deltaTime))
                RecibirDeteccion();
        }

        if (Derrota)
            return;
        foreach (MonedaTunel moneda in mapa.Monedas)
        {
            if (!moneda.gameObject.activeSelf || Vector2.Distance(mapa.Jugador.position, moneda.transform.position) > 0.82f)
                continue;
            moneda.gameObject.SetActive(false);
            monedas++;
            partida.RegistrarObjeto(moneda.Id, 10);
            guardarAvance = true;
            audioFaro.Moneda();
        }

        if (!recogida && Vector2.Distance(mapa.Jugador.position, mapa.Pieza.transform.position) < 1.05f)
        {
            recogida = true;
            mapa.Pieza.Recoger(partida);
            guardarAvance = true;
            Avisar("Lente recuperada. Entra por la puerta iluminada.");
        }

        if (guardarAvance)
        {
            guardarAvance = false;
            DatosPartida datos = partida.Capturar(gameObject.scene.name);
            datos.refugioTunel = refugioActual;
            if (!GuardadoPartida.Guardar(datos, out string mensaje))
                Avisar(mensaje);
        }

        if (Vector2.Distance(mapa.Jugador.position, mapa.Salida) < 1.1f)
        {
            if (recogida)
                Completar();
            else if (Time.time > hastaAviso)
                Avisar("Recoge la lente dorada para abrir la salida.");
        }
    }

    private void LeerMovimiento()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
            return;

        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) movimiento.x += 1;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) movimiento.x -= 1;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) movimiento.y += 1;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) movimiento.y -= 1;
        movimiento = movimiento.normalized;

        if (movimiento.x != 0)
            mapa.AspectoJugador.flipX = movimiento.x < 0;
        mapa.AspectoJugador.sprite = movimiento != Vector2.zero && (int)(Time.time * 9) % 2 == 0
            ? mapa.Caminando : mapa.Quieto;
    }

    private void FixedUpdate()
    {
        if (mapa != null && mapa.Jugador != null)
            mapa.Jugador.linearVelocity = movimiento * velocidad;
    }

    private void LateUpdate()
    {
        if (mapa != null)
            MoverCamara();
    }

    private void MoverCamara()
    {
        Vector3 posicion = mapa.Jugador.transform.position;
        mapa.Camara.transform.position = new Vector3(posicion.x, posicion.y, -10);
    }

    private void RevisarRefugio()
    {
        if (refugioActual + 1 >= mapa.Refugios.Length)
            return;

        if (Vector2.Distance(mapa.Jugador.position, mapa.Refugios[refugioActual + 1]) < 2.6f)
        {
            refugioActual++;
            guardarAvance = true;
            Avisar("Refugio activado");
        }
    }

    private void RecibirDeteccion()
    {
        partida.PerderVida();
        guardarAvance = !Derrota;

        movimiento = Vector2.zero;
        mapa.Jugador.linearVelocity = Vector2.zero;
        mapa.Jugador.position = mapa.Refugios[refugioActual];
        audioFaro.Alarma();
        reaparicion = Time.time + 1.3f;
        Avisar("Te detectaron. Volviste al último refugio.");
    }

    private void Completar()
    {
        completado = true;
        movimiento = Vector2.zero;
        if (!Application.CanStreamedLevelBeLoaded(escenaFinal))
            return;

        DatosPartida datos = partida.Capturar(escenaFinal);
        if (!GuardadoPartida.Guardar(datos, out string mensaje))
        {
            Avisar(mensaje);
            return;
        }

        SceneManager.LoadScene(escenaFinal);
    }

    private void Avisar(string mensaje)
    {
        aviso = mensaje;
        hastaAviso = Time.time + 3.5f;
    }

    private void OnGUI()
    {
        if (mapa == null)
            return;

        const float ancho = 960;
        const float alto = 540;
        float escala = Mathf.Min(Screen.width / ancho, Screen.height / alto);
        GUI.matrix = Matrix4x4.TRS(
            new Vector3((Screen.width - ancho * escala) * 0.5f, (Screen.height - alto * escala) * 0.5f),
            Quaternion.identity, Vector3.one * escala);

        Panel(new Rect(20, 18, 390, 80));
        Texto(new Rect(35, 27, 370, 32), "TÚNEL DE VIGILANCIA", 24, new Color32(99, 247, 209, 255));
        Texto(new Rect(35, 60, 370, 24),
            "El faro de la quebrada",
            16, Color.white);
        Panel(new Rect(718, 18, 222, 80));
        Texto(new Rect(734, 28, 183, 30), $"Refugio {refugioActual + 1}  ·  ◈ {monedas}", 21, Color.white);
        Texto(new Rect(734, 62, 183, 24), recogida ? "Lente recuperada" : "Busca la lente dorada", 15, Color.white);

        Panel(new Rect(20, 474, 920, 46));
        string instrucciones = recogida ? "Lleva la lente al portal turquesa."
            : "WASD o flechas   ·   Evita los haces   ·   Sigue el pasillo hasta la lente";
        Texto(new Rect(35, 484, 890, 30), Time.time < hastaAviso ? aviso : instrucciones, 18, Color.white);

        if (!Derrota && !completado)
            return;

        Panel(new Rect(252, 160, 456, 225));
        string titulo = Derrota ? "Sin vidas" : "Lente recuperada";
        Texto(new Rect(277, 179, 403, 42), titulo, 34, Color.white);
        int segundos = Mathf.FloorToInt(tiempo);
        Texto(new Rect(280, 227, 400, 30), $"Puntos {Puntaje}   ·   Tiempo {segundos / 60:00}:{segundos % 60:00}", 20, Color.white);

        bool volverAlSelector = Derrota || (completado && !Application.CanStreamedLevelBeLoaded(escenaFinal));
        if (volverAlSelector && Application.CanStreamedLevelBeLoaded(escenaMenu) &&
            GUI.Button(new Rect(280, 302, 170, 44), "Volver al menú"))
            SceneManager.LoadScene(escenaMenu);
        if (completado && Application.CanStreamedLevelBeLoaded(escenaFinal) &&
            GUI.Button(new Rect(280, 302, 170, 44), "Reintentar guardado"))
            Completar();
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
