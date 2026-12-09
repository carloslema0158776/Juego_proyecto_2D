using UnityEngine;

// Define cómo se activa, se consulta y se reinicia un interruptor.
public abstract class Interruptor : MonoBehaviour
{
    public bool Activo { get; protected set; }

    public abstract void Activar();

    public virtual void Reiniciar()
    {
        Activo = false;
    }
}
