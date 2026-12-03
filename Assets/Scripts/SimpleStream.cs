using UnityEngine;

/// <summary>
/// Riacho simples (faixa azul). No Inspector: ⋮ → Build Stream.
/// Use se o riacho do EldoriaLife sumiu.
/// </summary>
public class SimpleStream : MonoBehaviour
{
    [SerializeField] Vector3 size = new Vector3(22f, 0.05f, 2.2f);
    [SerializeField] Color waterColor = new Color(0.25f, 0.45f, 0.75f, 0.85f);

    void Awake()
    {
        ApplyColor();
    }

    [ContextMenu("Build Stream")]
    public void BuildStream()
    {
        ClearChildren();

        var water = GameObject.CreatePrimitive(PrimitiveType.Cube);
        water.name = "Water";
        water.transform.SetParent(transform, false);
        water.transform.localPosition = Vector3.zero;
        water.transform.localRotation = Quaternion.identity;
        water.transform.localScale = size;

        // Água não precisa empurrar o jogador; a ponte é que se anda.
        var col = water.GetComponent<Collider>();
        if (col != null)
        {
            if (Application.isPlaying) Destroy(col);
            else DestroyImmediate(col);
        }

        ApplyColor();
    }

    [ContextMenu("Apply Color")]
    public void ApplyColor()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            var renderer = child.GetComponent<Renderer>();
            if (renderer == null) continue;
            renderer.sharedMaterial = MakeColorMaterial(waterColor);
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
