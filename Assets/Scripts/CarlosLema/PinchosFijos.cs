// Mantiene los pinchos activos todo el tiempo. Responsable: Carlos Lema.
public sealed class PinchosFijos : Trampa
{
    protected override bool HaceDanio => true;
}
