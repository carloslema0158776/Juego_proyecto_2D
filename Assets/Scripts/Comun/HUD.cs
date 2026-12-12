using UnityEngine;

// Muestra las vidas (corazones) y el puntaje del GameManager en los niveles que lo activan — Nicolás Pazos.
[RequireComponent(typeof(GameManager))]
public sealed class HUD : MonoBehaviour
{
    private const float TamanoCorazon = 22f;
    private const float EspacioCorazon = 26f;

    private GameManager gestor;
    private int vidas;
    private int puntaje;
    private Sprite corazonLleno;
    private Sprite corazonVacio;

    private void OnEnable()
    {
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

    // El nivel activa el HUD y le pasa las imágenes de los corazones.
    public void Mostrar(Sprite lleno, Sprite vacio)
    {
        corazonLleno = lleno;
        corazonVacio = vacio;
    }

    // El nivel lo apaga al cerrarse, para que no se dibuje en otras escenas.
    public void Ocultar()
    {
        corazonLleno = null;
        corazonVacio = null;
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
        if (corazonLleno == null || corazonVacio == null)
            return;

        // Se dibuja encima del panel del nivel.
        GUI.depth = -1;

        int totalCorazones = Mathf.Max(GameManager.VidasIniciales, vidas);
        float derecha = Screen.width - 30f;
        for (int i = 0; i < totalCorazones; i++)
        {
            Sprite corazon = i < vidas ? corazonLleno : corazonVacio;
            float x = derecha - totalCorazones * EspacioCorazon + i * EspacioCorazon;
            DibujarIcono(corazon, new Rect(x, 21f, TamanoCorazon, TamanoCorazon));
        }

        var estilo = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight };
        GUI.Label(new Rect(derecha - 146f, 47f, 146f, 22f), $"Puntos {puntaje}", estilo);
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
