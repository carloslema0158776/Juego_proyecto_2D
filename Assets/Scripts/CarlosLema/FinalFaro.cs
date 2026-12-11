
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Presenta el faro encendido y el resumen del estado común. Responsable: Carlos Lema.
public sealed class FinalFaro : MonoBehaviour
{
    private const string EscenaMenu = "MenuPrincipal";
    private const float InicioLuz = .65f;
    private static readonly Color Oro = new Color32(255, 205, 125, 255);
    private static readonly Color TextoSuave = new Color32(182, 199, 211, 255);

    private Texture2D noche;
    private Texture2D amanecer;
    private Texture2D haz;
    private DatosPartida resumen;
    private readonly List<string> objetos = new();
    private float entrada;
    private Vector2 desplazamiento;

    private void Start()
    {
        entrada = Time.unscaledTime;
        noche = PaisajeFaro.Crear(false);
        ApagarLinterna(noche);
        amanecer = PaisajeFaro.Crear(true);
        haz = CrearHaz();

        resumen = LeerPartida();
        if (resumen?.objetos == null)
            return;

        foreach (string id in resumen.objetos)
            objetos.Add(NombreObjeto(id));
    }

    private DatosPartida LeerPartida()
    {
        foreach (var componente in FindObjectsByType<MonoBehaviour>())
        {
            if (componente is IEstadoPartida partida)
                return partida.Capturar(gameObject.scene.name);
        }

        if (GuardadoPartida.Cargar(out DatosPartida datos, out _) && datos.nivel == gameObject.scene.name)
            return datos;

        return null;
    }

    private void OnGUI()
    {
        if (noche == null)
            return;

        Matrix4x4 previa = GUI.matrix;
        float escala = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        var margen = new Vector3((Screen.width - 960f * escala) * .5f, (Screen.height - 540f * escala) * .5f);
        GUI.matrix = Matrix4x4.TRS(margen, Quaternion.identity, new Vector3(escala, escala, 1));
        var pantalla = new Rect(0, 0, 960, 540);
        float tiempo = Time.unscaledTime - entrada;
        GUI.DrawTexture(pantalla, noche);
        float luz = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((tiempo - InicioLuz) / 1.25f));
        if (luz > 0f)
        {
            GUI.color = new Color(1, 1, 1, luz);
            GUI.DrawTexture(pantalla, amanecer);
            DibujarHaz(tiempo, luz);
            GUI.color = Color.white;
        }

        if (tiempo >= InicioLuz)
            DibujarResumen();
        GUI.matrix = previa;
    }

    private void DibujarResumen()
    {
        PaisajeFaro.Caja(new Rect(34, 34, 442, 472), new Color32(12, 23, 36, 249));
        PaisajeFaro.Caja(new Rect(34, 34, 442, 3), Oro);
        PaisajeFaro.Texto(new Rect(57, 56, 396, 48), "El faro vuelve a brillar", 31, Color.white);
        PaisajeFaro.Texto(new Rect(59, 107, 386, 31), "Resumen de la partida", 18, TextoSuave);

        DibujarDato(58, "Puntaje", resumen == null ? "—" : resumen.puntaje.ToString());
        DibujarDato(258, "Tiempo", resumen == null ? "—" : FormatoTiempo(resumen.segundos));
        PaisajeFaro.Texto(new Rect(59, 240, 390, 28), "Objetos recuperados", 19, Color.white);
        DibujarObjetos();

        if (PaisajeFaro.Boton(430, "Volver al menú"))
            SceneManager.LoadScene(EscenaMenu);
    }

    private static void DibujarDato(float x, string etiqueta, string valor)
    {
        PaisajeFaro.Caja(new Rect(x, 153, 192, 72), new Color32(24, 42, 56, 255));
        PaisajeFaro.Texto(new Rect(x + 13, 158, 160, 23), etiqueta, 15, TextoSuave);
        PaisajeFaro.Texto(new Rect(x + 11, 177, 175, 42), valor, 28, Oro);
    }

    private void DibujarObjetos()
    {
        if (objetos.Count == 0)
        {
            string mensaje = resumen == null ? "Abre el final desde una partida completada." : "Sin objetos recuperados.";
            PaisajeFaro.Texto(new Rect(59, 276, 384, 66), mensaje, 17, TextoSuave);
            return;
        }

        var area = new Rect(59, 273, 391, 136);
        var contenido = new Rect(0, 0, 366, objetos.Count * 32);
        desplazamiento = GUI.BeginScrollView(area, desplazamiento, contenido);
        for (int i = 0; i < objetos.Count; i++)
        {
            float y = i * 32;
            PaisajeFaro.Caja(new Rect(0, y + 5, 3, 19), Oro);
            PaisajeFaro.Texto(new Rect(12, y, 345, 28), objetos[i], 17, TextoSuave);
        }
        GUI.EndScrollView();
    }

    private static string FormatoTiempo(float tiempo)
    {
        int segundos = Mathf.FloorToInt(Mathf.Max(0f, tiempo));
        return $"{segundos / 60:00}:{segundos % 60:00}";
    }

    private static string NombreObjeto(string id)
    {
        return id switch
        {
            "estacion" => "Bobina de la estación",
            "lente-del-faro" => "Lente del faro",
            "puente" => "Pieza del puente",
            _ => id.Replace('-', ' ').Replace('_', ' ')
        };
    }

    private static void ApagarLinterna(Texture2D imagen)
    {
        for (int x = 360; x <= 372; x++)
            for (int y = 139; y < 150; y++)
                imagen.SetPixel(x, y, new Color32(45, 55, 67, 255));
        imagen.Apply();
    }

    private void DibujarHaz(float tiempo, float intensidad)
    {
        var linterna = new Vector3(733f, 250f, 0f);
        Matrix4x4 previa = GUI.matrix;
        var giro = Quaternion.Euler(0f, 0f, -24f + Mathf.Sin(tiempo * .8f) * 18f);
        GUI.matrix = previa * Matrix4x4.TRS(linterna, giro, Vector3.one);
        GUI.color = new Color(1f, .87f, .57f, intensidad * .63f);
        GUI.DrawTexture(new Rect(0, -70, 226, 140), haz);
        GUI.matrix = previa;
    }

    private static Texture2D CrearHaz()
    {
        const int ancho = 155, alto = 70;
        var imagen = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        imagen.filterMode = FilterMode.Point;
        for (int x = 0; x < ancho; x++)
        {
            float avance = x / (ancho - 1f);
            float radio = Mathf.Lerp(2f, 34f, avance);
            for (int y = 0; y < alto; y++)
            {
                float borde = Mathf.Abs(y - 34.5f);
                float alfa = Mathf.Clamp01((radio - borde) / 4f) * (1f - avance);
                imagen.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }
        imagen.Apply();
        return imagen;
    }

    private void OnDestroy()
    {
        Destroy(noche);
        Destroy(amanecer);
        Destroy(haz);
    }
}
