using UnityEngine;

public class IsoCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = new Vector3(0f, 18f, -12f);
    [Tooltip("Quanto maior, mais a câmera acompanha rápido. 30–50 = bem ágil. 0 = cola na hora.")]
    [SerializeField] float followSpeed = 25f;
    [SerializeField] bool instantFollow = false;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 wanted = target.position + offset;

        if (instantFollow || followSpeed <= 0f)
            transform.position = wanted;
        else
            transform.position = Vector3.Lerp(transform.position, wanted, 1f - Mathf.Exp(-followSpeed * Time.deltaTime));

        transform.LookAt(target.position);
    }
}
