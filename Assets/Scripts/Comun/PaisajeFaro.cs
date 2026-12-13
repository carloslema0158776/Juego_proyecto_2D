using UnityEngine;

// Dibuja una postal de la quebrada en píxeles y los controles de ambas escenas — Christian Guerrero.
public static class PaisajeFaro
{
    public static Texture2D Crear(bool amanecer)
    {
        const int ancho = 480, alto = 270;
        var imagen = new Texture2D(ancho, alto, TextureFormat.RGB24, false);
        imagen.filterMode = FilterMode.Point;
        var azar = new System.Random(32);
        Color cielo = amanecer ? new Color32(80, 77, 126, 255) : new Color32(14, 25, 57, 255);
        Color horizonte = amanecer ? new Color32(255, 180, 113, 255) : new Color32(114, 102, 135, 255);
        for (int x = 0; x < ancho; x++)
        {
            float sierra = 77 + 16 * Mathf.Sin(x * 0.036f) + 9 * Mathf.Cos(x * 0.085f);
            float costa = 35 + 10 * Mathf.Sin(x * 0.052f) + 40 * Mathf.Exp(-Mathf.Pow((x - 365) / 46f, 2));
            for (int y = 0; y < alto; y++)
            {
                Color color = Color.Lerp(horizonte, cielo, Mathf.InverseLerp(75, 270, y));
                if (Vector2.Distance(new Vector2(x, y), new Vector2(300, 157)) < 21)
                    color = new Color32(255, 225, 168, 255);
                if (y < sierra) color = new Color32(59, 63, 91, 255);
                if (y < 68) color = Color.Lerp(new Color32(20, 50, 69, 255), horizonte, 0.22f);
                if (y < 68 && (y % 5 == 0) && Mathf.Sin(x * 0.23f + y) > 0.48f)
                    color = new Color32(101, 127, 140, 255);
                if (y < costa) color = new Color32(24, 34, 47, 255);
                float radio = Mathf.Lerp(11, 6, Mathf.InverseLerp(68, 140, y));
                if (y >= 70 && y < 140 && Mathf.Abs(x - 366) <= radio)
                    color = y > 99 && y < 111 ? new Color32(183, 81, 62, 255) : new Color32(227, 204, 170, 255);
                if (y >= 139 && y < 150 && Mathf.Abs(x - 366) < 7)
                    color = new Color32(255, 217, 125, 255);
                if (y >= 150 && y < 160 && Mathf.Abs(x - 366) <= 159 - y)
                    color = new Color32(36, 43, 56, 255);
                if (y > 175 && azar.Next(750) == 0) color = new Color32(230, 218, 193, 255);
                imagen.SetPixel(x, y, color);
            }
        }
        imagen.Apply();
        return imagen;
    }

    public static void Fondo(Texture2D paisaje)
    {
        GUI.matrix = Matrix4x4.Scale(new Vector3(Screen.width / 960f, Screen.height / 540f, 1));
        GUI.DrawTexture(new Rect(0, 0, 960, 540), paisaje);
        Caja(new Rect(38, 39, 415, 460), new Color32(13, 25, 39, 243));
        Caja(new Rect(38, 39, 415, 4), new Color32(229, 179, 99, 255));
    }

    public static void Caja(Rect rect, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    public static void Texto(Rect rect, string texto, int puntos, Color color)
    {
        var estilo = new GUIStyle(GUI.skin.label) { fontSize = puntos, wordWrap = true };
        estilo.normal.textColor = color;
        GUI.Label(rect, texto, estilo);
    }

    public static bool Boton(float y, string texto)
    {
        var rect = new Rect(68, y, 350, 40);
        Caja(rect, rect.Contains(Event.current.mousePosition) ? new Color32(52, 99, 104, 255) : new Color32(37, 63, 77, 255));
        Texto(new Rect(84, y + 5, 320, 34), texto, 20, Color.white);
        return GUI.Button(rect, GUIContent.none, GUIStyle.none);
    }
}
