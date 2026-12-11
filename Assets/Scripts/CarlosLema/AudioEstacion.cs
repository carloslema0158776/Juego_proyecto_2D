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
    [SerializeField] private TextAsset creditos;

    private float siguientePaso;
    private bool mostrarCreditos;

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

    private void OnGUI()
    {
        float x = Screen.width - 146f;
        float y = Screen.height - 36f;
        if (GUI.Button(new Rect(x, y, 132f, 24f), "Créditos de audio"))
            mostrarCreditos = !mostrarCreditos;

        if (!mostrarCreditos)
            return;

        float ancho = Mathf.Min(370f, Screen.width - 28f);
        var panel = new Rect(Screen.width - ancho - 14f, y - 105f, ancho, 96f);
        GUI.Box(panel, "Audio de la Estación");
        var texto = new GUIStyle(GUI.skin.label) { wordWrap = true };
        GUI.Label(new Rect(panel.x + 10f, panel.y + 24f, ancho - 20f, 65f), creditos.text, texto);
    }
}
