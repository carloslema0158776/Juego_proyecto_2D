using UnityEngine;

// Mantiene un ángulo y hace pausas regulares — Christian Guerrero.
public sealed class FocoFijo : Foco
{
    [SerializeField] private float angulo = -90f;

    public void Orientar(float valor) => angulo = valor;

    protected override float Direccion(float tiempo) => angulo;
    protected override bool EstaEncendido(float tiempo) => tiempo % 5f < 2.9f;
}
