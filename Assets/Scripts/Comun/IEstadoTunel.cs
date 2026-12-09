// Acceso del túnel al estado del GameManager común — Christian Guerrero.
public interface IEstadoTunel
{
    int Vidas { get; }
    int Puntaje { get; }
    bool TieneObjeto(string identificador);
    void PerderVida();
    void RegistrarObjeto(string identificador, int puntos);
    DatosPartida Capturar(string nivel);
}
