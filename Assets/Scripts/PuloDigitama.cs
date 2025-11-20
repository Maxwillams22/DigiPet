using UnityEngine;

public class PuloDigitama : MonoBehaviour
{
    public Rigidbody rb;
    public float forcaPulo = 5f;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }

    public void Pular()
    {
      //  rb.AddForce(Vector3.up * forcaPulo, ForceMode.Impulse);
    }
}
