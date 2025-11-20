using UnityEngine;

public class ExplosaoOvo : MonoBehaviour
{
    public LayerMask camadaCacos;
    public float forcaExplosao = 300f;
    public float raioExplosao = 1.5f;
    public Transform origemExplosao;

    public void Explodir()
    {
        Collider[] cacos = Physics.OverlapSphere(origemExplosao.position, raioExplosao, camadaCacos);

        foreach (Collider caco in cacos)
        {
            Rigidbody rb = caco.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false; // Ativa física nos cacos
                rb.AddExplosionForce(forcaExplosao, origemExplosao.position, raioExplosao);
            }
        }
    }
}
