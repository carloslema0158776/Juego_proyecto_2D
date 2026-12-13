using UnityEngine;

// Anima el giro de la moneda y conserva su identificador — Christian Guerrero.
public sealed class MonedaTunel : MonoBehaviour
{
    public string Id => gameObject.name;
    private Vector3 centro;
    private void Start() => centro = transform.position;
    private void Update()
    {
        float fase = Time.time * 4 + centro.x;
        transform.localScale = new Vector3(0.12f + 0.54f * Mathf.Abs(Mathf.Cos(fase)), 0.73f, 1);
        transform.position = centro + Vector3.up * (0.12f * Mathf.Sin(fase));
    }
}
