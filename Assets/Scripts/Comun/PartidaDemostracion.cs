using UnityEngine;
using UnityEngine.SceneManagement;

// Mantiene una partida de prueba cuando el gestor del grupo aún no está en el menú — Christian Guerrero.
public sealed class PartidaDemostracion : MonoBehaviour, IEstadoPartida
{
    private DatosPartida datos;
    public int Vidas => datos.vidas;
    public int Puntaje => datos.puntaje;
    private void Awake() => DontDestroyOnLoad(gameObject);
    private void Update()
    {
        string escena = SceneManager.GetActiveScene().name;
        if (datos != null && datos.vidas > 0 && escena is "Puente" or "Estacion" or "Tunel")
            datos.segundos += Time.deltaTime;
    }
    public bool TieneObjeto(string id) => datos.objetos.Contains(id);
    public void PerderVida() => datos.vidas = Mathf.Max(0, datos.vidas - 1);
    public void RegistrarObjeto(string id, int puntos)
    {
        if (TieneObjeto(id)) return;
        datos.objetos.Add(id);
        datos.puntaje += puntos;
    }
    public DatosPartida Capturar(string nivel) =>
        new DatosPartida(nivel, Vidas, Puntaje, datos.segundos, datos.objetos);
    public void Restaurar(DatosPartida partida) => datos = partida;
    private void OnGUI()
    {
        if (datos != null && SceneManager.GetActiveScene().name == "Tunel")
            GUI.Box(new Rect(20, Screen.height * 0.21f, 178, 27), $"Vidas {Vidas}   ·   Puntos {Puntaje}");
    }
}
