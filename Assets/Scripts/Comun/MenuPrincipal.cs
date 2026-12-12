using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Abre una aventura, recupera un guardado y presenta los créditos — Christian Guerrero.
public sealed class MenuPrincipal : MonoBehaviour
{
    private Texture2D paisaje;
    private IEstadoPartida estado;
    private bool creditos;
    private string aviso = "";
    private void Start()
    {
        gameObject.AddComponent<Camera>();
        gameObject.AddComponent<AudioListener>();
        var audio = gameObject.AddComponent<AudioFaro>();
        audio.Ambiente(new float[] { 1, 1.25f, 1.5f, 1.125f, 0.75f, 1, 1.25f, 1.125f }, 0.68f);
        paisaje = PaisajeFaro.Crear(false);
        foreach (var componente in FindObjectsByType<MonoBehaviour>())
            if (componente is IEstadoPartida gestor) { estado = gestor; break; }
        if (estado == null)
            estado = new GameObject("Partida de demostración").AddComponent<PartidaDemostracion>();
    }

    private void Jugar(string nivel)
    {
        if (!Application.CanStreamedLevelBeLoaded(nivel))
        {
            aviso = "Este nivel estará disponible cuando se integre su escena.";
            return;
        }
        var datos = new DatosPartida(nivel, 3, 0, 0, new List<string>());
        if (!GuardadoPartida.Guardar(datos, out aviso)) return;
        estado.Restaurar(datos);
        SceneManager.LoadScene(nivel);
    }

    private void OnGUI()
    {
        if (!paisaje) return;
        GUI.matrix = Matrix4x4.Scale(new Vector3(Screen.width / 960f, Screen.height / 540f, 1));
        GUI.DrawTexture(new Rect(0, 0, 960, 540), paisaje);
        PaisajeFaro.Caja(new Rect(0, 0, 960, 12), new Color32(255, 207, 81, 255));
        Titulo();
        if (creditos)
        {
            PaisajeFaro.Caja(new Rect(196, 165, 570, 288), new Color32(22, 38, 66, 250));
            PaisajeFaro.Texto(new Rect(225, 183, 510, 165),
                "Créditos\nNicolás Pazos · Puente\nCarlos Lema · Estación\nChristian Guerrero · Túnel\nGráficos 2D de Kenney.\nAudio de la Estación · Síntesis original", 23, Color.white);
            if (GUI.Button(new Rect(328, 369, 308, 48), "Volver al selector")) creditos = false;
            return;
        }

        Tarjeta(60, "01", "Puente", "Puente", new Color32(52, 138, 173, 255));
        Tarjeta(350, "02", "Estación", "Estacion", new Color32(133, 84, 156, 255));
        Tarjeta(640, "03", "Túnel", "Tunel", new Color32(29, 145, 128, 255));
        if (GUI.Button(new Rect(220, 434, 190, 39), "Continuar"))
            GuardadoPartida.Continuar(estado.Restaurar, out aviso);
        if (GUI.Button(new Rect(419, 434, 151, 39), "Créditos")) creditos = true;
        if (GUI.Button(new Rect(579, 434, 151, 39), "Salir")) Application.Quit();
        if (!string.IsNullOrEmpty(aviso))
        {
            PaisajeFaro.Caja(new Rect(80, 482, 800, 42), new Color32(26, 39, 58, 245));
            PaisajeFaro.Texto(new Rect(100, 486, 765, 34), aviso, 19, Color.white);
        }
    }

    private static void Titulo()
    {
        string titulo = "AVENTURA";
        var estilo = new GUIStyle(GUI.skin.label) { fontSize = 76, fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter };
        estilo.normal.textColor = new Color32(19, 29, 49, 255);
        GUI.Label(new Rect(0, 49, 960, 104), titulo, estilo);
        estilo.normal.textColor = new Color32(255, 208, 69, 255);
        GUI.Label(new Rect(0, 43, 960, 104), titulo, estilo);
    }

    private void Tarjeta(float x, string numero, string nombre, string escena, Color color)
    {
        bool disponible = Application.CanStreamedLevelBeLoaded(escena);
        Rect boton = new Rect(x, 230, 260, 154);
        if (boton.Contains(Event.current.mousePosition)) boton.y -= 4;
        PaisajeFaro.Caja(new Rect(x + 5, boton.y + 7, 260, 154), new Color32(17, 31, 45, 255));
        PaisajeFaro.Caja(boton, color);
        PaisajeFaro.Caja(new Rect(x, boton.y, 260, 6), new Color32(255, 222, 129, 255));
        PaisajeFaro.Texto(new Rect(x + 20, boton.y + 15, 200, 34), "NIVEL " + numero, 17, Color.white);
        PaisajeFaro.Texto(new Rect(x + 18, boton.y + 44, 225, 59), nombre, 40, Color.white);
        PaisajeFaro.Texto(new Rect(x + 20, boton.y + 110, 220, 35),
            disponible ? "Jugar  ►" : "Próximamente", 20, Color.white);
        if (GUI.Button(boton, GUIContent.none, GUIStyle.none)) Jugar(escena);
    }
    private void OnDestroy() { if (paisaje) Destroy(paisaje); }
}
