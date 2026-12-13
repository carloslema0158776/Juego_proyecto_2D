using UnityEngine;

// Genera notas y efectos cortos del faro — Christian Guerrero.
public sealed class AudioFaro : MonoBehaviour
{
    private AudioSource efectos;
    private AudioSource musica;
    private AudioClip tono;
    private AudioClip roce;
    private float siguienteNota;
    private int compas;
    private float[] melodia;
    private float intervalo;

    private void Awake()
    {
        efectos = gameObject.AddComponent<AudioSource>();
        musica = gameObject.AddComponent<AudioSource>();
    }

    // Si Unity descarga un sonido generado, se reconstruye al volver a usarlo.
    private AudioClip ObtenerClip(bool ruido)
    {
        if (ruido)
        {
            if (roce == null) roce = CrearClip(true);
            return roce;
        }
        if (tono == null) tono = CrearClip(false);
        return tono;
    }

    private AudioClip CrearClip(bool ruido)
    {
        const int frecuencia = 22050;
        int cantidad = ruido ? 3000 : 14000;
        var muestras = new float[cantidad];
        var azar = new System.Random(17);
        for (int i = 0; i < cantidad; i++)
        {
            float t = (float)i / frecuencia;
            float onda = Mathf.Sin(2 * Mathf.PI * 330 * t);
            if (ruido)
                onda = (float)azar.NextDouble() * 0.5f - 0.25f + Mathf.Sin(550 * t);
            float envolvente = Mathf.Min(1, t * 160) * Mathf.Exp(-6f * i / cantidad);
            muestras[i] = onda * envolvente * 0.55f;
        }
        var clip = AudioClip.Create(ruido ? "Percusión" : "Campana", cantidad, 1, frecuencia, false);
        clip.SetData(muestras, 0);
        return clip;
    }

    public void Ambiente(float[] notas, float pulso)
    {
        melodia = notas;
        intervalo = pulso;
    }

    private void Update()
    {
        if (melodia == null || Time.unscaledTime < siguienteNota) return;
        musica.pitch = melodia[compas++ % melodia.Length];
        musica.PlayOneShot(ObtenerClip(false), 0.19f);
        siguienteNota = Time.unscaledTime + intervalo;
    }

    public void Paso() => Sonar(ObtenerClip(true), 0.72f, 0.22f);
    public void Motor(float volumen) => Sonar(ObtenerClip(true), 1.8f, volumen);
    public void Moneda() => Sonar(ObtenerClip(false), 2.4f, 0.75f);
    public void Alarma() => Sonar(ObtenerClip(false), 0.52f, 0.65f);

    private void Sonar(AudioClip clip, float altura, float volumen)
    {
        efectos.pitch = altura;
        efectos.PlayOneShot(clip, volumen);
    }

    private void OnDestroy()
    {
        Destroy(tono);
        Destroy(roce);
    }
}
