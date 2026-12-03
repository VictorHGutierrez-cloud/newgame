using UnityEngine;

/// <summary>
/// Coloque no Cube (jogador). Perto de um Interactable, mostra o prompt e lê a tecla F.
/// </summary>
public class PlayerInteract : MonoBehaviour
{
    [SerializeField] KeyCode interactKey = KeyCode.F;
    [SerializeField] float searchRange = 6f;

    Interactable current;
    string banner;
    float bannerUntil;

    void Update()
    {
        current = FindNearest();

        if (current != null && Input.GetKeyDown(interactKey))
        {
            banner = current.Message;
            bannerUntil = Time.time + 4f;
            Debug.Log("[Eldoria] " + banner);
        }

        if (Time.time > bannerUntil) banner = null;
    }

    Interactable FindNearest()
    {
        var all = Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None);
        Interactable best = null;
        float bestDist = searchRange;

        for (int i = 0; i < all.Length; i++)
        {
            var it = all[i];
            if (it == null) continue;
            float d = Vector3.Distance(transform.position, it.transform.position);
            if (d <= it.Radius && d < bestDist)
            {
                best = it;
                bestDist = d;
            }
        }
        return best;
    }

    void OnGUI()
    {
        var box = new GUIStyle(GUI.skin.box);
        box.fontSize = 18;
        box.alignment = TextAnchor.MiddleCenter;
        box.normal.textColor = Color.white;

        if (current != null && string.IsNullOrEmpty(banner))
        {
            string tip = "[ " + interactKey + " ]  " + current.Prompt;
            GUI.Box(new Rect(Screen.width * 0.5f - 140f, Screen.height - 90f, 280f, 44f), tip, box);
        }

        if (!string.IsNullOrEmpty(banner))
        {
            var msg = new GUIStyle(GUI.skin.box);
            msg.fontSize = 16;
            msg.wordWrap = true;
            msg.alignment = TextAnchor.MiddleCenter;
            msg.normal.textColor = Color.white;
            GUI.Box(new Rect(Screen.width * 0.5f - 220f, 40f, 440f, 70f), banner, msg);
        }
    }
}
