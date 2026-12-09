using System.Collections;
using UnityEngine;

// Devuelve el interruptor a reposo cuando se agota su ventana.
public sealed class InterruptorMomentaneo : Interruptor
{
    [SerializeField] private float segundos = 16f;
    private Coroutine temporizador;

    public float Segundos
    {
        get => segundos;
        set => segundos = Mathf.Clamp(value, 5f, 45f);
    }

    private void OnValidate()
    {
        Segundos = segundos;
    }

    public override void Activar()
    {
        Reiniciar();
        Activo = true;
        temporizador = StartCoroutine(Apagar());
    }

    public override void Reiniciar()
    {
        if (temporizador != null)
            StopCoroutine(temporizador);

        temporizador = null;
        base.Reiniciar();
    }

    private IEnumerator Apagar()
    {
        yield return new WaitForSeconds(Segundos);
        Activo = false;
        temporizador = null;
    }
}
