using UnityEngine;

public class ControleDeEntrada : MonoBehaviour
{
    //public Rigidbody bichinhoRb;
    public float forcaPulo = 5f;
    public ExplosaoOvo explosaoOvo; // Referência ao script de explosão
    public GameObject modeloAtual;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {

            Animator anim = modeloAtual.GetComponent<Animator>();
            anim.SetTrigger("pulo");
            // Faz o bichinho pular
/*            if (bichinhoRb != null)
            {
              //  bichinhoRb.isKinematic = false;
              //  bichinhoRb.AddForce(Vector3.up * forcaPulo, ForceMode.Impulse);
            }*/

            // Ativa a explosão do ovo
            if (explosaoOvo != null)
            {
                explosaoOvo.Explodir();
            }
        }
    }
}
