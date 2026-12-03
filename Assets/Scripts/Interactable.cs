using UnityEngine;

/// <summary>
/// Coloque na casinha (ou em qualquer objeto). O PlayerInteract procura o mais perto.
/// </summary>
public class Interactable : MonoBehaviour
{
    [SerializeField] string prompt = "Falar";
    [SerializeField] [TextArea] string message = "Uma casinha quieta da Eldoria. Cheira a madeira e feno.";
    [SerializeField] float radius = 3f;

    public string Prompt => prompt;
    public string Message => message;
    public float Radius => radius;

    public bool IsInRange(Vector3 from)
    {
        return Vector3.Distance(from, transform.position) <= radius;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.3f, 1f, 0.4f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
#endif
}
