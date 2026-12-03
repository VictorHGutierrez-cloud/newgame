using UnityEngine;

/// <summary>
/// Monta uma casinha de blocos. No Inspector: ⋮ → Build Cottage.
/// Materiais são reaplicados no Play (Shader.Find falha no menu do Editor e deixa rosa no Prefab).
/// </summary>
public class SimpleCottage : MonoBehaviour
{
    [SerializeField] Color wallColor = new Color(0.72f, 0.58f, 0.42f);
    [SerializeField] Color roofColor = new Color(0.35f, 0.45f, 0.28f);
    [SerializeField] Color doorColor = new Color(0.28f, 0.18f, 0.1f);
    [SerializeField] Color chimneyColor = new Color(0.45f, 0.4f, 0.38f);

    void Awake()
    {
        ApplyColors();
    }

    [ContextMenu("Build Cottage")]
    public void BuildCottage()
    {
        ClearChildren();

        MakePart("Walls", new Vector3(0f, 1f, 0f), new Vector3(3.2f, 2f, 2.6f));
        MakePart("Roof", new Vector3(0f, 2.35f, 0f), new Vector3(3.6f, 0.7f, 3f));
        MakePart("Door", new Vector3(0f, 0.7f, -1.35f), new Vector3(0.7f, 1.4f, 0.12f));
        MakePart("Chimney", new Vector3(1.1f, 2.9f, 0.4f), new Vector3(0.45f, 1f, 0.45f));

        ApplyColors();
    }

    [ContextMenu("Apply Colors")]
    public void ApplyColors()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            var renderer = child.GetComponent<Renderer>();
            if (renderer == null) continue;
            renderer.sharedMaterial = MakeColorMaterial(ColorFor(child.name));
        }
    }

    Color ColorFor(string partName)
    {
        if (partName == "Roof") return roofColor;
        if (partName == "Door") return doorColor;
        if (partName == "Chimney") return chimneyColor;
        return wallColor;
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
    }

    static Material MakeColorMaterial(Color color)
    {
        var shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            Debug.LogError("SimpleCottage: nenhum shader encontrado.");
            return null;
        }

        var mat = new Material(shader);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        return mat;
    }
}
