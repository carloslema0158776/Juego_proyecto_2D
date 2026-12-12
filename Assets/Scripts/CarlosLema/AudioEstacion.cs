using UnityEngine;

// Reproduce el ambiente y los efectos de la Estación. Responsable: Carlos Lema.
public sealed class AudioEstacion : MonoBehaviour
{
    [SerializeField] private AudioSource ambiente;
    [SerializeField] private AudioSource efectos;
    [SerializeField] private AudioClip paso;
    [SerializeField] private AudioClip ficha;
    [SerializeField] private AudioClip golpe;
    [SerializeField] private AudioClip banderin;
    [SerializeField] private AudioClip bobina;

    private float siguientePaso;

    private void Start()
    {
        ambiente.Play();
    }

    public void Caminar(bool caminando)
    {
        if (!caminando || Time.time < siguientePaso)
            return;

        efectos.PlayOneShot(paso, .44f);
        siguientePaso = Time.time + .37f;
    }

    public void Ficha() => efectos.PlayOneShot(ficha, .65f);
    public void Golpe() => efectos.PlayOneShot(golpe, .80f);
    public void Banderin() => efectos.PlayOneShot(banderin, .64f);
    public void Bobina() => efectos.PlayOneShot(bobina, .74f);
}
