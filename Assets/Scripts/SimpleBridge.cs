using UnityEngine;

/// <summary>
/// Ponte com piso contínuo (um Deck só) + corrimãos.
/// ⋮ → Build Bridge. Assim o CharacterController consegue andar em cima.
/// </summary>
public class SimpleBridge : MonoBehaviour
{
    [SerializeField] float length = 8f;
    [SerializeField] float width = 1.8f;
    [SerializeField] float thickness = 0.25f;
    [SerializeField] float railHeight = 0.75f;
    [SerializeField] Color woodColor = new Color(0.42f, 0.28f, 0.14f);
    [SerializeField] Color railColor = new Color(0.32f, 0.2f, 0.1f);

    void Awake()
    {
        EnsureColliders();
        ApplyColors();
    }

    [ContextMenu("Build Bridge")]
    public void BuildBridge()
    {
        ClearChildren();

        // Um piso só = sem fresta entre tábuas para o jogador cair/atravessar.
        MakePart(
            "Deck",
            new Vector3(0f, thickness * 0.5f, 0f),
            new Vector3(width, thickness, length));

        MakePart(
            "Rail_L",
            new Vector3(-width * 0.5f, railHeight * 0.5f, 0f),
            new Vector3(0.12f, railHeight, length));
        MakePart(
            "Rail_R",
            new Vector3(width * 0.5f, railHeight * 0.5f, 0f),
            new Vector3(0.12f, railHeight, length));

        EnsureColliders();
        ApplyColors();
    }

    [ContextMenu("Ensure Colliders")]
    public void EnsureColliders()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i).gameObject;
            var box = child.GetComponent<BoxCollider>();
            if (box == null) box = child.AddComponent<BoxCollider>();
            box.enabled = true;
            box.isTrigger = false;
        }
    }

    [ContextMenu("Apply Colors")]
    public void ApplyColors()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            var renderer = child.GetComponent<Renderer>();
            if (renderer == null) continue;
            bool rail = child.name.StartsWith("Rail");
            renderer.sharedMaterial = MakeColorMaterial(rail ? railColor : woodColor);
        }
    }

    void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
        }
    }

    void MakePart(string name, Vector3 localPos, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(transform, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = scale;

        var box = go.GetComponent<BoxCollider>();
        if (box == null) box = go.AddComponent<BoxCollider>();
        box.enabled = true;
        box.isTrigger = false;
    }

    static Material MakeColorMaterial(Color color)
    {
        var shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null) return null;

        var mat = new Material(shader);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        return mat;
    }
}
