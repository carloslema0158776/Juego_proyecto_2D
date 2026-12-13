using System.Collections;
using UnityEngine;

// Alterna entre ocultarse, avisar y causar daño. Responsable: Carlos Lema.
public sealed class PinchosRetractiles : Trampa
{
    private enum Fase { Ocultos, Avisando, Activos }

    [SerializeField] private SpriteRenderer pinchos;
    [SerializeField] private float tiempoDeAviso = .75f;
    private Fase fase;

    public float TiempoDeAviso
    {
        get => tiempoDeAviso;
        set => tiempoDeAviso = Mathf.Clamp(value, .3f, 2f);
    }

    protected override bool HaceDanio => fase == Fase.Activos;

    private void OnValidate()
    {
        TiempoDeAviso = tiempoDeAviso;
    }

    private void Start()
    {
        StartCoroutine(Ciclo());
    }

    private IEnumerator Ciclo()
    {
        while (true)
        {
            switch (fase)
            {
                case Fase.Ocultos:
                    pinchos.enabled = false;
                    yield return new WaitForSeconds(2.35f);
                    fase = Fase.Avisando;
                    break;
                case Fase.Avisando:
                    pinchos.enabled = true;
                    pinchos.color = new Color(1f, .83f, .22f);
                    yield return new WaitForSeconds(TiempoDeAviso);
                    fase = Fase.Activos;
                    break;
                case Fase.Activos:
                    pinchos.color = new Color(1f, .30f, .25f);
                    yield return new WaitForSeconds(1.1f);
                    fase = Fase.Ocultos;
                    break;
            }
        }
    }
}
