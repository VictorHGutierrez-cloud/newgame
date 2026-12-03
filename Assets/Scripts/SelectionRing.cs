using UnityEngine;

public class SelectionRing : MonoBehaviour
{
    [SerializeField] float radius = 0.85f;
    [SerializeField] float heightOffset = 0.02f;
    [SerializeField] Color color = new Color(0.25f, 1f, 0.35f, 0.55f);

    Transform ring;

    void Start()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "SelectionRing";
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, heightOffset, 0f);
        go.transform.localScale = new Vector3(radius * 2f, 0.01f, radius * 2f);

        Object.Destroy(go.GetComponent<Collider>());

        var renderer = go.GetComponent<MeshRenderer>();
        var shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        var mat = new Material(shader);
        mat.color = color;
        renderer.material = mat;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        ring = go.transform;
    }

    void LateUpdate()
    {
        if (ring == null) return;
        ring.position = new Vector3(transform.position.x, heightOffset, transform.position.z);
        ring.rotation = Quaternion.identity;
    }
}
