// Conserva la activación hasta que se reinicia la secuencia.
public sealed class InterruptorEnclavado : Interruptor
{
    public override void Activar()
    {
        Activo = true;
    }
}
