using System.Collections.Generic;
using UnityEngine;

// Construye los siete pasillos y sus elementos visuales — Christian Guerrero.
public sealed class MapaTunel : MonoBehaviour
{
    public const int Pasillos = 7;
    private const float Largo = 88f;
    private const float Alto = 9f;
    private static readonly Color Fondo = new Color32(9, 17, 29, 255);
    private static readonly Color Piso = new Color32(24, 40, 55, 255);
    private static readonly Color Muro = new Color32(55, 78, 89, 255);
    private static readonly Color Turquesa = new Color32(75, 240, 208, 255);
    private static readonly Color Dorado = new Color32(255, 211, 96, 255);

    [SerializeField] private Texture2D explorador = null;
    [SerializeField] private Texture2D exploradorPaso = null;
    [SerializeField] private Texture2D texturaPared = null;

    [SerializeField] private Material materialSinLuz = null;

    private Sprite cuadrado;
    private Sprite cono;
    private Sprite piedra;

    public List<MonedaTunel> Monedas { get; } = new List<MonedaTunel>();
    public List<DronTunel> Drones { get; } = new List<DronTunel>();
    public List<Foco> Focos { get; } = new List<Foco>();
    public Vector2[] Refugios { get; } = new Vector2[Pasillos];
    public Rigidbody2D Jugador { get; private set; }
    public SpriteRenderer AspectoJugador { get; private set; }
    public Sprite Quieto { get; private set; }
    public Sprite Caminando { get; private set; }
    public PiezaTunel Pieza { get; private set; }
    public Vector2 Salida { get; private set; }
    public Camera Camara { get; private set; }

    public void Construir()
    {
        cuadrado = CrearSprite(Texture2D.whiteTexture);
        piedra = texturaPared ? CrearSprite(texturaPared) : cuadrado;
        cono = CrearCono();
        Quieto = explorador ? CrearSprite(explorador) : cuadrado;
        Caminando = exploradorPaso ? CrearSprite(exploradorPaso) : Quieto;

        for (int pasillo = 0; pasillo < Pasillos; pasillo++)
            ConstruirPasillo(pasillo);

        float centro = (Pasillos - 1) * Alto / 2f;
        Pared(new Vector2(-0.5f, centro), new Vector2(1, Pasillos * Alto + 1));
        Pared(new Vector2(Largo + 0.5f, centro), new Vector2(1, Pasillos * Alto + 1));
        Pared(new Vector2(Largo / 2, -Alto / 2), new Vector2(Largo, 1));
        Pared(new Vector2(Largo / 2, (Pasillos - 0.5f) * Alto), new Vector2(Largo, 1));

        float final = (Pasillos - 1) * Alto;
        Pieza = Figura("Lente del faro", new Vector2(Largo - 8, final), Vector2.one * 0.85f,
            Dorado, 7, cuadrado).gameObject.AddComponent<PiezaTunel>();
        Pieza.transform.rotation = Quaternion.Euler(0, 0, 45);
        Salida = new Vector2(Largo - 2.2f, final);
        Figura("Salida al faro", Salida, new Vector2(2.2f, 3.1f), Turquesa, 2, cuadrado);
        Figura("Marco de salida", Salida, new Vector2(1.8f, 2.7f), Fondo, 3, cuadrado);
        Figura("Umbral", Salida, new Vector2(1.5f, 2.4f), new Color32(32, 110, 104, 255), 4, cuadrado);

        AspectoJugador = Figura("Explorador", Refugios[0], new Vector2(1.12f, 1.35f), Color.white, 10, Quieto);
        // El objeto físico conserva escala 1. Solo se escala su sprite.
        Transform visual = AspectoJugador.transform;
        GameObject cuerpo = new GameObject("Jugador");
        cuerpo.transform.SetParent(transform);
        cuerpo.transform.position = Refugios[0];
        visual.SetParent(cuerpo.transform, true);
        Jugador = cuerpo.AddComponent<Rigidbody2D>();
        Jugador.gravityScale = 0;
        Jugador.freezeRotation = true;
        Jugador.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        Jugador.interpolation = RigidbodyInterpolation2D.Interpolate;
        cuerpo.AddComponent<CircleCollider2D>().radius = 0.33f;

        var objetoCamara = new GameObject("Cámara del túnel", typeof(Camera), typeof(AudioListener));
        objetoCamara.transform.SetParent(transform);
        Camara = objetoCamara.GetComponent<Camera>();
        Camara.tag = "MainCamera";
        Camara.orthographic = true;
        Camara.orthographicSize = 6.8f;
        Camara.clearFlags = CameraClearFlags.SolidColor;
        Camara.backgroundColor = Fondo;
        Physics2D.SyncTransforms();
    }

    private void ConstruirPasillo(int pasillo)
    {
        float y = pasillo * Alto;
        bool haciaDerecha = pasillo % 2 == 0;
        Figura("Piso", new Vector2(Largo / 2, y), new Vector2(Largo, Alto), Piso, -6, cuadrado);
        for (int x = 2; x < Largo; x += 4)
        {
            Figura("Junta del suelo", new Vector2(x, y), new Vector2(0.035f, Alto), Muro, -5, cuadrado);
            Figura("Marca de ruta", new Vector2(x, y), new Vector2(1.05f, 0.1f),
                new Color32(66, 117, 127, 255), -4, cuadrado);
        }

        for (int x = 8; x < Largo; x += 16)
        {
            Vector2 baseTubo = new Vector2(x, y + 3.65f);
            Figura("Conducto de cobre", baseTubo, new Vector2(9, 0.18f),
                new Color32(129, 87, 66, 255), -3, cuadrado);
            Figura("Junta de presión", baseTubo, new Vector2(0.32f, 0.35f), Muro, -2, cuadrado);
            for (int rejilla = 0; rejilla < 5; rejilla++)
                Figura("Rejilla", new Vector2(x + rejilla * 0.24f, y - 3.1f),
                    new Vector2(0.12f, 0.68f), Fondo, -3, cuadrado);
        }

        Refugios[pasillo] = new Vector2(haciaDerecha ? 3 : Largo - 3, y);
        Figura("Refugio", Refugios[pasillo], new Vector2(3.3f, 2.2f), new Color32(25, 91, 89, 255), -3, cuadrado);
        Figura("Baliza", Refugios[pasillo] + Vector2.up, new Vector2(3.3f, 0.14f), Turquesa, -2, cuadrado);
        Figura("Baliza", Refugios[pasillo] + Vector2.down, new Vector2(3.3f, 0.14f), Turquesa, -2, cuadrado);

        if (pasillo < Pasillos - 1)
        {
            const float hueco = 6;
            float centroPared = (Largo + (haciaDerecha ? -hueco : hueco)) / 2f;
            Pared(new Vector2(centroPared, y + Alto / 2), new Vector2(Largo - hueco, 0.65f));
        }

        for (int tramo = 0; tramo < 4; tramo++)
        {
            float x = 14f + tramo * 19f + (pasillo % 3 - 1) * 1.2f;
            float lado = (tramo + pasillo) % 2 == 0 ? 1f : -1f;
            Vector2 puesto = new Vector2(x, y + lado * 3.65f);
            Vector2 lugarMoneda = new Vector2(x + 5, y - lado);
            var moneda = Figura($"moneda-{pasillo + 1}-{tramo + 1}", lugarMoneda,
                Vector2.one, Dorado, 7, cuadrado);
            var brillo = Figura("Grabado", lugarMoneda, new Vector2(0.18f, 0.55f),
                new Color32(177, 103, 32, 255), 8, cuadrado);
            brillo.transform.SetParent(moneda.transform, true);
            Monedas.Add(moneda.gameObject.AddComponent<MonedaTunel>());
            bool gira = pasillo > 0 && (tramo + pasillo) % 3 != 0;
            CrearFoco(puesto, -90f * lado, gira);

            if (pasillo > 0)
            {
                Pared(new Vector2(x - 3.3f, y - lado * 1.9f), new Vector2(1.2f, 2.15f));
                Pared(new Vector2(x + 3.3f, y + lado * 1.65f), new Vector2(1.2f, 1.75f));
            }
        }
    }

    private void CrearFoco(Vector2 posicion, float angulo, bool gira)
    {
        GameObject soporte = new GameObject(gira ? "Foco giratorio" : "Foco fijo");
        soporte.transform.SetParent(transform);
        soporte.transform.position = posicion;
        Foco foco;
        if (gira)
        {
            FocoGiratorio giratorio = soporte.AddComponent<FocoGiratorio>();
            giratorio.Orientar(angulo);
            foco = giratorio;
        }
        else
        {
            FocoFijo fijo = soporte.AddComponent<FocoFijo>();
            fijo.Orientar(angulo);
            foco = fijo;
        }

        var lampara = Figura("Lámpara", posicion, new Vector2(0.65f, 0.44f), Dorado, 6, cuadrado);
        lampara.transform.SetParent(soporte.transform, true);
        if (gira)
        {
            Drones.Add(soporte.AddComponent<DronTunel>());
            for (int lado = -1; lado <= 1; lado += 2)
            {
                var rotor = Figura("Rotor", posicion + Vector2.right * lado * 0.52f,
                    new Vector2(0.55f, 0.14f), Turquesa, 7, cuadrado);
                rotor.transform.SetParent(soporte.transform, true);
            }
        }
        SpriteRenderer haz = Figura("Haz", posicion, Vector2.one, Dorado, 1, cono);
        haz.transform.SetParent(soporte.transform, true);
        foco.Preparar(haz);
        Focos.Add(foco);
    }

    private void Pared(Vector2 centro, Vector2 tamano)
    {
        GameObject pared = Figura("Muro", centro, tamano, Muro, 3, cuadrado).gameObject;
        pared.layer = Foco.CapaMuros;
        pared.AddComponent<BoxCollider2D>();

        if (tamano.x > 6)
        {
            for (float x = centro.x - tamano.x / 2 + 1; x < centro.x + tamano.x / 2; x += 2)
                Figura("Remache", new Vector2(x, centro.y), Vector2.one * 0.36f,
                    new Color32(158, 188, 188, 255), 4, piedra);
        }
    }

    private SpriteRenderer Figura(string nombre, Vector2 posicion, Vector2 tamano,
        Color color, int orden, Sprite sprite)
    {
        var figura = new GameObject(nombre);
        figura.transform.SetParent(transform);
        figura.transform.position = posicion;
        figura.transform.localScale = new Vector3(tamano.x, tamano.y, 1);
        SpriteRenderer dibujo = figura.AddComponent<SpriteRenderer>();
        dibujo.sprite = sprite;
        if (materialSinLuz != null)
            dibujo.sharedMaterial = materialSinLuz;
        dibujo.color = color;
        dibujo.sortingOrder = orden;
        return dibujo;
    }

    private static Sprite CrearSprite(Texture2D textura)
    {
        return Sprite.Create(textura, new Rect(0, 0, textura.width, textura.height),
            new Vector2(0.5f, 0.5f), textura.width, 0, SpriteMeshType.FullRect);
    }

    private static Sprite CrearCono()
    {
        const int radio = 80;
        var textura = new Texture2D(radio, radio * 2, TextureFormat.RGBA32, false);
        textura.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < textura.height; y++)
        {
            for (int x = 0; x < textura.width; x++)
            {
                Vector2 punto = new Vector2(x + 0.5f, y + 0.5f - radio);
                bool dentro = punto.magnitude <= radio &&
                    Mathf.Abs(Mathf.Atan2(punto.y, punto.x) * Mathf.Rad2Deg) <= Foco.Semiangulo;
                float opacidad = dentro ? Mathf.Lerp(0.92f, 0.18f, punto.magnitude / radio) : 0;
                textura.SetPixel(x, y, new Color(1, 1, 1, opacidad));
            }
        }
        textura.Apply();
        return Sprite.Create(textura, new Rect(0, 0, radio, radio * 2),
            new Vector2(0, 0.5f), radio, 0, SpriteMeshType.FullRect);
    }
}
