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

    private void Jugar()
    {
        string primera = Application.CanStreamedLevelBeLoaded("Puente") ? "Puente" : "Tunel";
        var datos = new DatosPartida(primera, 3, 0, 0, new List<string>());
        if (!GuardadoPartida.Guardar(datos, out aviso)) return;
        estado.Restaurar(datos);
        SceneManager.LoadScene(primera);
    }

    private void OnGUI()
    {
        if (!paisaje) return;
        PaisajeFaro.Fondo(paisaje);
        PaisajeFaro.Texto(new Rect(68, 66, 350, 106), creditos ? "Créditos" : "El faro de la quebrada", 43, Color.white);
        if (creditos)
        {
            PaisajeFaro.Texto(new Rect(68, 183, 350, 190),
                "Nicolás Pazos · Puente\nCarlos Lema · Estación\nChristian Guerrero · Túnel\n\nGráficos de personajes y recursos 2D de Kenney.", 20, Color.white);
            if (PaisajeFaro.Boton(385, "Volver")) creditos = false;
            return;
        }
        if (PaisajeFaro.Boton(188, "Jugar")) Jugar();
        if (PaisajeFaro.Boton(237, "Continuar")) GuardadoPartida.Continuar(estado.Restaurar, out aviso);
        if (PaisajeFaro.Boton(286, "Créditos")) creditos = true;
        if (PaisajeFaro.Boton(335, "Salir")) Application.Quit();
        PaisajeFaro.Texto(new Rect(68, 395, 350, 88), aviso, 17, Color.white);
    }
    private void OnDestroy() { if (paisaje) Destroy(paisaje); }
}
