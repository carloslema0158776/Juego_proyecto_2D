using UnityEngine;

// Coordina el nivel del Puente: cámara, explorador y avance — Nicolás Pazos.
public sealed class NivelPuente : MonoBehaviour
{
    private static readonly Color ColorAbismo = new Color32(14, 22, 38, 255);

    private Camera camara;

    private void Start()
    {
        CrearCamara();
    }

    private void CrearCamara()
    {
        var objetoCamara = new GameObject("Cámara del puente", typeof(Camera), typeof(AudioListener));
        objetoCamara.transform.SetParent(transform);
        objetoCamara.transform.position = new Vector3(0, 0, -10);
        camara = objetoCamara.GetComponent<Camera>();
        camara.tag = "MainCamera";
        camara.orthographic = true;
        camara.orthographicSize = 6.5f;
        camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = ColorAbismo;
    }

    private void OnGUI()
    {
        GUI.color = new Color(0.035f, 0.07f, 0.12f, 0.95f);
        GUI.DrawTexture(new Rect(20, 18, 390, 80), Texture2D.whiteTexture);
        GUI.color = Color.white;

        var titulo = new GUIStyle(GUI.skin.label) { fontSize = 24 };
        titulo.normal.textColor = new Color32(255, 211, 96, 255);
        GUI.Label(new Rect(35, 27, 370, 32), "PUENTE DE LA QUEBRADA", titulo);

        var subtitulo = new GUIStyle(GUI.skin.label) { fontSize = 16 };
        subtitulo.normal.textColor = Color.white;
        GUI.Label(new Rect(35, 60, 370, 24), "El faro de la quebrada", subtitulo);
    }
}
