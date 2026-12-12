using UnityEngine;
using UnityEngine.Events;

// Conecta el botón Continuar del menú con el guardado — Christian Guerrero.
public sealed class ContinuarPartida : MonoBehaviour
{
    [SerializeField] private MonoBehaviour gameManager = null;
    [SerializeField] private UnityEvent<string> mostrarMensaje = new UnityEvent<string>();

    public void Continuar()
    {
        if (!(gameManager is IEstadoPartida estado))
        {
            mostrarMensaje.Invoke("Falta conectar el gestor de la partida.");
            return;
        }

        if (!GuardadoPartida.Continuar(estado.Restaurar, out string mensaje))
            mostrarMensaje.Invoke(mensaje);
    }
}
