using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Lee y escribe el progreso entre sesiones — Christian Guerrero.
public static class GuardadoPartida
{
    private static string Ruta => Path.Combine(Application.persistentDataPath, "partida.json");

    public static bool Guardar(DatosPartida datos, out string mensaje)
    {
        if (!Validar(datos, out mensaje))
            return false;

        string temporal = Ruta + ".tmp";
        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(temporal, JsonUtility.ToJson(datos, true));
            // El guardado anterior se conserva hasta completar la escritura.
            if (File.Exists(Ruta))
                File.Replace(temporal, Ruta, null);
            else
                File.Move(temporal, Ruta);
            return true;
        }
        catch (IOException)
        {
            mensaje = "No se pudo escribir la partida.";
        }
        catch (UnauthorizedAccessException)
        {
            mensaje = "La carpeta de guardado no permite escritura.";
        }

        return false;
    }

    public static bool Cargar(out DatosPartida datos, out string mensaje)
    {
        datos = null;
        try
        {
            var leida = new DatosPartida(null, -1, -1, -1f, new List<string>())
            {
                version = 0,
                objetos = null
            };
            JsonUtility.FromJsonOverwrite(File.ReadAllText(Ruta), leida);
            if (!Validar(leida, out mensaje))
                return false;
            datos = leida;
            return true;
        }
        catch (FileNotFoundException)
        {
            mensaje = "Todavía no hay una partida guardada.";
        }
        catch (DirectoryNotFoundException)
        {
            mensaje = "Todavía no hay una partida guardada.";
        }
        catch (ArgumentException)
        {
            mensaje = "El archivo de partida está dañado.";
        }
        catch (IOException)
        {
            mensaje = "No se pudo leer la partida.";
        }
        catch (UnauthorizedAccessException)
        {
            mensaje = "La partida guardada no tiene permiso de lectura.";
        }

        return false;
    }

    public static bool Continuar(Action<DatosPartida> restaurar, out string mensaje)
    {
        if (!Cargar(out DatosPartida datos, out mensaje))
            return false;

        restaurar(datos);
        SceneManager.LoadScene(datos.nivel);
        return true;
    }

    private static bool Validar(DatosPartida datos, out string mensaje)
    {
        mensaje = "La partida guardada contiene datos inválidos.";
        if (datos == null || datos.version != 1 || datos.vidas < 1 || datos.puntaje < 0 ||
            datos.segundos < 0 || float.IsNaN(datos.segundos) || float.IsInfinity(datos.segundos) ||
            datos.objetos == null || string.IsNullOrWhiteSpace(datos.nivel))
            return false;

        var identificadores = new HashSet<string>(StringComparer.Ordinal);
        foreach (string objeto in datos.objetos)
        {
            if (string.IsNullOrWhiteSpace(objeto) || !identificadores.Add(objeto))
                return false;
        }

        if (datos.nivel != "Puente" && datos.nivel != "Estacion" &&
            datos.nivel != "Tunel" && datos.nivel != "Final")
            return false;
        if (datos.hayPosicion && (!float.IsFinite(datos.x) || !float.IsFinite(datos.y) ||
            !float.IsFinite(datos.avancePlataforma) || datos.puntoControl < 0 || datos.plataforma < 0))
            return false;

        if (!Application.CanStreamedLevelBeLoaded(datos.nivel))
        {
            mensaje = "La escena del guardado no está incluida en la compilación.";
            return false;
        }

        mensaje = "";
        return true;
    }
}
