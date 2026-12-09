using UnityEngine;

// Barre un arco a ambos lados de su eje — Christian Guerrero.
public sealed class FocoGiratorio : Foco
{
    [SerializeField] private float eje = -90f;
    [SerializeField, Range(10f, 100f)] private float giroMaximo = 67f;

    public void Orientar(float valor) => eje = valor;

    protected override float Direccion(float tiempo) => eje + Mathf.Sin(tiempo * 1.6f) * giroMaximo;
}
