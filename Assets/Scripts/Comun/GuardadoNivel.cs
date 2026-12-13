using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Guarda el avance al abandonar un nivel y en puntos de control — Christian Guerrero.
public sealed class GuardadoNivel : MonoBehaviour
{
    private Transform jugador;
    private string siguiente;
    private string error;
    private float proximoGuardado;
    private bool saliendo;
    public int PuntoControl { get; set; }
    public Action<DatosPartida> PrepararPosicion { get; set; }

    public DatosPartida Iniciar(Transform personaje)
    {
        jugador = personaje;
        proximoGuardado = Time.unscaledTime + 5;
        DatosPartida datos = GameManager.Instancia.TomarProgreso(gameObject.scene.name);
        if (datos == null)
            return null;

        PuntoControl = datos.puntoControl;
        if (datos.hayPosicion)
            jugador.position = new Vector3(datos.x, datos.y, jugador.position.z);
        return datos;
    }

    private void LateUpdate()
    {
        if (saliendo || jugador == null)
            return;

        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            VolverAlMenu();
        else if (Time.unscaledTime >= proximoGuardado && GameManager.Instancia.Vidas > 0)
            Guardar();
    }

    public void VolverAlMenu()
    {
        if (GameManager.Instancia.Vidas > 0 && !Guardar())
            return;
        saliendo = true;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public bool Guardar()
    {
        proximoGuardado = Time.unscaledTime + 5;
        if (saliendo || jugador == null || GameManager.Instancia.Vidas <= 0)
            return false;

        if (!string.IsNullOrEmpty(siguiente))
            return GuardadoPartida.Guardar(GameManager.Instancia.Capturar(siguiente), out error);

        DatosPartida datos = GameManager.Instancia.Capturar(gameObject.scene.name);
        datos.hayPosicion = true;
        datos.x = jugador.position.x;
        datos.y = jugador.position.y;
        datos.puntoControl = PuntoControl;
        if (datos.nivel == "Tunel")
            datos.refugioTunel = PuntoControl;
        PrepararPosicion?.Invoke(datos);
        return GuardadoPartida.Guardar(datos, out error);
    }

    public void MarcarVictoria(string destino)
    {
        siguiente = destino;
        Guardar();
    }

    public void Avanzar()
    {
        if (!Guardar())
            return;
        saliendo = true;
        SceneManager.LoadScene(siguiente);
    }

    private void OnApplicationPause(bool pausa)
    {
        if (pausa && jugador != null)
            Guardar();
    }

    private void OnApplicationQuit()
    {
        if (jugador != null)
            Guardar();
    }

    private void OnGUI()
    {
        if (string.IsNullOrEmpty(error))
            return;
        GUI.Box(new Rect(Screen.width / 2f - 190, 105, 380, 34), error);
        if (!string.IsNullOrEmpty(siguiente) &&
            GUI.Button(new Rect(Screen.width / 2f - 90, 145, 180, 34), "Reintentar guardado"))
            Avanzar();
    }
}
