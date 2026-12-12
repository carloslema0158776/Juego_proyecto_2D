using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Muestra las vidas y el puntaje del GameManager en las escenas de juego — Nicolás Pazos.
[RequireComponent(typeof(GameManager))]
public sealed class HUD : MonoBehaviour
{
    private static readonly List<string> EscenasConHud = new List<string> { "Puente", "Estacion", "Tunel" };

    private GameManager gestor;
    private int vidas;
    private int puntaje;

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
        if (!EscenasConHud.Contains(SceneManager.GetActiveScene().name))
            return;

        var zona = new Rect(20, Screen.height * 0.21f, 210, 32);
        GUI.color = new Color(0.035f, 0.07f, 0.12f, 0.95f);
        GUI.DrawTexture(zona, Texture2D.whiteTexture);
        GUI.color = Color.white;

        var estilo = new GUIStyle(GUI.skin.label) { fontSize = 17, alignment = TextAnchor.MiddleCenter };
        estilo.normal.textColor = Color.white;
        GUI.Label(zona, $"Vidas {vidas}   ·   Puntos {puntaje}", estilo);
    }
}
