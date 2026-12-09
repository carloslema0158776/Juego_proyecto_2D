// Describe los datos que aporta un objeto al inventario.
public interface IRecolectable
{
    string Id { get; }
    string Nombre { get; }
    int Puntos { get; }
}
