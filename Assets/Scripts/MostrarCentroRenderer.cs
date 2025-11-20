using UnityEngine;

public class MostrarCentroRenderer : MonoBehaviour
{
    void OnDrawGizmos()
    {
        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(rend.bounds.center, 0.1f); // Mostra o centro dos bounds
        }
    }
}
