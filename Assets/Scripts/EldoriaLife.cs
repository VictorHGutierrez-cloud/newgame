using UnityEngine;

/// <summary>
/// Atmosfera da Eldoria + árvores (modelo real ou pinheiros provisórios) + riacho.
/// Materiais das árvores são montados em runtime (evita .mat rosa).
/// </summary>
public class EldoriaLife : MonoBehaviour
{
    const string LeafTexPath = "Assets/Models/Trees/Textures/Leaf.png";
    const string LeafNorPath = "Assets/Models/Trees/Textures/Leaf nor.png";
    const string BarkTexPath = "Assets/Models/Trees/Textures/Bark.png";
    const string BarkNorPath = "Assets/Models/Trees/Textures/Bark nor.png";
    const string BranchTexPath = "Assets/Models/Trees/Textures/Branch.png";
    const string BranchNorPath = "Assets/Models/Trees/Textures/Branch nor.png";

    [Header("Atmosfera")]
    [SerializeField] Color fogColor = new Color(0.72f, 0.78f, 0.82f, 1f);
    [SerializeField] float fogDensity = 0.018f;
    [SerializeField] Color ambientColor = new Color(0.55f, 0.48f, 0.42f, 1f);
    [SerializeField] Color sunColor = new Color(1f, 0.82f, 0.62f, 1f);
    [SerializeField] Vector3 sunEuler = new Vector3(28f, -35f, 0f);

    [Header("Chão")]
    [SerializeField] Renderer groundRenderer;
    [SerializeField] Color grassColor = new Color(0.35f, 0.55f, 0.28f, 1f);

    [Header("Árvores")]
    [Tooltip("Arraste RealisticTrees (ou um Prefab de UMA árvore) aqui.")]
    [SerializeField] GameObject treePrefab;
    [SerializeField] int treeCount = 8;
    [SerializeField] float areaRadius = 16f;
    [SerializeField] int seed = 42;
    [SerializeField] float treeScale = 1f;
    [SerializeField] bool keepPlaceholderPinesIfNoPrefab = true;
    [SerializeField] bool applyTreeMaterials = true;

    [Header("Riacho")]
    [SerializeField] bool spawnStream = true;
    [SerializeField] Vector3 streamCenter = new Vector3(0f, 0.03f, 2.5f);
    [SerializeField] Vector3 streamScale = new Vector3(22f, 0.05f, 2.2f);
    [SerializeField] Color waterColor = new Color(0.25f, 0.45f, 0.75f, 0.85f);

    Material leafMaterial;
    Material barkMaterial;
    Material branchMaterial;

    void Start()
    {
        BuildTreeMaterials();
        ApplyAtmosphere();
        PaintGround();
        SpawnTrees();
        if (spawnStream) SpawnStream();
    }

    void BuildTreeMaterials()
    {
        var leafTex = LoadTex(LeafTexPath);
        var leafNor = LoadTex(LeafNorPath);
        var barkTex = LoadTex(BarkTexPath);
        var barkNor = LoadTex(BarkNorPath);
        var branchTex = LoadTex(BranchTexPath);
        var branchNor = LoadTex(BranchNorPath);

        leafMaterial = MakeTexturedMaterial("TreeLeafRuntime", leafTex, leafNor, true);
        barkMaterial = MakeTexturedMaterial("TreeBarkRuntime", barkTex, barkNor, false);
        branchMaterial = MakeTexturedMaterial("TreeBranchRuntime", branchTex, branchNor, true);

        if (leafTex == null)
            Debug.LogWarning("EldoriaLife: não achou Leaf.png em " + LeafTexPath);
        if (barkTex == null)
            Debug.LogWarning("EldoriaLife: não achou Bark.png em " + BarkTexPath);
    }

    static Texture2D LoadTex(string assetPath)
    {
#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
#else
        return null;
#endif
    }

    static Material MakeTexturedMaterial(string name, Texture2D albedo, Texture2D normal, bool cutout)
    {
        var shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Legacy Shaders/Diffuse");
        if (shader == null) shader = Shader.Find("Unlit/Texture");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        var mat = new Material(shader);
        mat.name = name;

        if (albedo != null)
        {
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", albedo);
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", albedo);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", Color.white);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
        }
        else if (mat.HasProperty("_Color"))
        {
            mat.SetColor("_Color", cutout ? new Color(0.25f, 0.55f, 0.2f) : new Color(0.4f, 0.25f, 0.12f));
        }

        if (normal != null && mat.HasProperty("_BumpMap"))
        {
            mat.SetTexture("_BumpMap", normal);
            mat.EnableKeyword("_NORMALMAP");
        }

        if (cutout && mat.HasProperty("_Mode"))
        {
            mat.SetFloat("_Mode", 1f);
            mat.SetOverrideTag("RenderType", "TransparentCutout");
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
            mat.SetInt("_ZWrite", 1);
            mat.DisableKeyword("_ALPHABLEND_ON");
            mat.EnableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 2450;
            if (mat.HasProperty("_Cutoff")) mat.SetFloat("_Cutoff", 0.35f);
        }

        return mat;
    }

    void ApplyAtmosphere()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;

        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = fogColor;
        }

        var sun = Object.FindFirstObjectByType<Light>();
        if (sun != null && sun.type == LightType.Directional)
        {
            sun.color = sunColor;
            sun.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(sunEuler);
        }
    }

    void PaintGround()
    {
        if (groundRenderer == null)
        {
            var plane = GameObject.Find("Plane");
            if (plane != null) groundRenderer = plane.GetComponent<Renderer>();
        }
        if (groundRenderer == null) return;
        groundRenderer.material = MakeColorMaterial(grassColor);
    }

    void SpawnTrees()
    {
        var root = new GameObject("Trees").transform;
        root.SetParent(transform, false);
        var rng = new System.Random(seed);

        for (int i = 0; i < treeCount; i++)
        {
            float ang = (float)(rng.NextDouble() * Mathf.PI * 2.0);
            float dist = Mathf.Lerp(5f, areaRadius, (float)rng.NextDouble());
            var pos = new Vector3(Mathf.Cos(ang) * dist, 0f, Mathf.Sin(ang) * dist);
            if (pos.sqrMagnitude < 9f) pos *= 1.8f;

            float yaw = (float)(rng.NextDouble() * 360.0);
            float scaleJitter = Mathf.Lerp(0.85f, 1.15f, (float)rng.NextDouble());

            if (treePrefab != null)
            {
                var tree = Instantiate(treePrefab, pos, Quaternion.Euler(0f, yaw, 0f), root);
                tree.name = "Tree_" + i;
                tree.transform.localScale = Vector3.one * treeScale * scaleJitter;
                if (applyTreeMaterials) ApplyMaterialsToTree(tree);
            }
            else if (keepPlaceholderPinesIfNoPrefab)
            {
                float h = Mathf.Lerp(2.2f, 4.2f, (float)rng.NextDouble());
                MakePlaceholderPine(root, pos, h, rng.Next());
            }
        }
    }

    void ApplyMaterialsToTree(GameObject tree)
    {
        if (leafMaterial == null && barkMaterial == null && branchMaterial == null) return;

        var renderers = tree.GetComponentsInChildren<Renderer>(true);
        for (int r = 0; r < renderers.Length; r++)
        {
            var renderer = renderers[r];
            var mats = renderer.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                string n = "";
                if (mats[i] != null) n += mats[i].name;
                n += " " + renderer.gameObject.name;
                n = n.ToLowerInvariant();

                if (barkMaterial != null && (n.Contains("bark") || n.Contains("trunk") || n.Contains("wood") || n.Contains("stem")))
                    mats[i] = barkMaterial;
                else if (branchMaterial != null && n.Contains("branch"))
                    mats[i] = branchMaterial;
                else if (leafMaterial != null)
                    mats[i] = leafMaterial;
            }
            renderer.materials = mats;
        }
    }

    void MakePlaceholderPine(Transform parent, Vector3 pos, float height, int localSeed)
    {
        var pine = new GameObject("Pine");
        pine.transform.SetParent(parent, false);
        pine.transform.position = pos;

        float trunkH = height * 0.28f;
        float crownH = height * 0.72f;

        var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(pine.transform, false);
        trunk.transform.localPosition = new Vector3(0f, trunkH * 0.5f, 0f);
        trunk.transform.localScale = new Vector3(0.28f, trunkH * 0.5f, 0.28f);
        trunk.GetComponent<Renderer>().material = barkMaterial != null ? barkMaterial : MakeColorMaterial(new Color(0.35f, 0.22f, 0.12f));

        var crown = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        crown.name = "Crown";
        crown.transform.SetParent(pine.transform, false);
        crown.transform.localPosition = new Vector3(0f, trunkH + crownH * 0.35f, 0f);
        float crownW = 0.9f + (localSeed % 5) * 0.08f;
        crown.transform.localScale = new Vector3(crownW, crownH * 0.45f, crownW);
        crown.GetComponent<Renderer>().material = leafMaterial != null ? leafMaterial : MakeColorMaterial(new Color(0.12f, 0.32f, 0.16f));
    }

    void SpawnStream()
    {
        var water = GameObject.CreatePrimitive(PrimitiveType.Cube);
        water.name = "Stream";
        water.transform.SetParent(transform, false);
        water.transform.position = streamCenter;
        water.transform.localScale = streamScale;
        Object.Destroy(water.GetComponent<Collider>());
        water.GetComponent<Renderer>().material = MakeColorMaterial(waterColor);
    }

    static Material MakeColorMaterial(Color color)
    {
        var shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        var mat = new Material(shader);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        return mat;
    }
}
