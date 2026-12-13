// Operaciones del GameManager para jugar y reanudar la partida — Christian Guerrero.
public interface IEstadoPartida
{
    int Vidas { get; }
    int Puntaje { get; }
    bool TieneObjeto(string identificador);
    void PerderVida();
    void RegistrarObjeto(string identificador, int puntos);
    DatosPartida Capturar(string nivel);
    void Restaurar(DatosPartida datos);
}
