using System;
using System.Collections.Generic;

// Datos serializables de una partida — Christian Guerrero.
[Serializable]
public sealed class DatosPartida
{
    public int version;
    public string nivel;
    public int vidas;
    public int puntaje;
    public float segundos;
    public List<string> objetos;
    public int refugioTunel;
    public int puntoControl;
    public bool hayPosicion;
    public float x;
    public float y;
    public int plataforma;
    public float avancePlataforma;

    public DatosPartida(string nivel, int vidas, int puntaje, float segundos, List<string> objetos)
    {
        version = 1;
        this.nivel = nivel;
        this.vidas = vidas;
        this.puntaje = puntaje;
        this.segundos = segundos;
        this.objetos = new List<string>(objetos);
    }
}
