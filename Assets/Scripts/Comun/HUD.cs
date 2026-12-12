using UnityEngine;
using UnityEngine.SceneManagement;

// Muestra las vidas y el puntaje del GameManager en las escenas de juego — Nicolás Pazos.
[RequireComponent(typeof(GameManager))]
public sealed class HUD : MonoBehaviour
{
    public static HUD Instancia { get; private set; }

    private GameManager gestor;
    private int vidas;
    private int puntaje;

    private void OnEnable()
    {
        Instancia = this;
        gestor = GetComponent<GameManager>();
        gestor.OnVidasCambiadas += ActualizarVidas;
        gestor.OnPuntajeCambiado += ActualizarPuntaje;

        // Al activarse muestra los valores actuales, sin esperar al próximo cambio.
        vidas = gestor.Vidas;
        puntaje = gestor.Puntaje;
    }

    private void OnDisable()
    {
        gestor.OnVidasCambiadas -= ActualizarVidas;
        gestor.OnPuntajeCambiado -= ActualizarPuntaje;
    }

    private void ActualizarVidas(int nuevasVidas)
    {
        vidas = nuevasVidas;
    }

    private void ActualizarPuntaje(int nuevoPuntaje)
    {
        puntaje = nuevoPuntaje;
    }

    private void OnGUI()
    {
        if (SceneManager.GetActiveScene().name != "Puente")
            return;

        var zona = new Rect(20, Screen.height * 0.21f, 210, 32);
        GUI.color = new Color(0.035f, 0.07f, 0.12f, 0.95f);
        GUI.DrawTexture(zona, Texture2D.whiteTexture);
        GUI.color = Color.white;

        var estilo = new GUIStyle(GUI.skin.label) { fontSize = 17, alignment = TextAnchor.MiddleCenter };
        estilo.normal.textColor = Color.white;
        GUI.Label(zona, $"Vidas {vidas}   ·   Puntos {puntaje}", estilo);
    }

    public void Cabecera(string nombre, string objetivo, string controles, Sprite lleno, Sprite vacio)
    {
        float ancho = Mathf.Max(240, Screen.width - 36);
        var panel = new Rect(18, 14, ancho, 82);
        DibujarFondo(panel, ColorPanel);
        DibujarFondo(new Rect(panel.x, panel.y, 3, panel.height), new Color(.48f, .84f, 1f));
        var titulo = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(30, 19, ancho - 112, 28), nombre, titulo);
        GUI.Label(new Rect(30, 47, ancho - 112, 22), objetivo);
        GUI.Label(new Rect(30, 68, ancho - 24, 22), controles);
        var datos = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight };
        GUI.Label(new Rect(panel.xMax - 160, 47, 146, 22), $"Puntos {puntaje}", datos);
        DibujarCorazones(panel, lleno, vacio);
    }

    private void DibujarCorazones(Rect panel, Sprite corazonLleno, Sprite corazonVacio)
    {
        int maxCorazones = Mathf.Max(3, vidas);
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
