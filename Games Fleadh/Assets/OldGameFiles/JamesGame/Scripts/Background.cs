using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Background : MonoBehaviour
{
    private GameObject player;
    public float scrollMultiplierX = 0.1f;
    public float scrollMultiplierY = 0.0f;

    private Renderer rend;
    private Vector3 lastPlayerPos;
    public bool fogUpFront = false;

    void Start()
    {
        player = GameObject.Find("Player");
        rend = GetComponent<Renderer>();
        if (player != null)
            lastPlayerPos = player.transform.position;

        if (fogUpFront)
        {
            MeshRenderer mr = GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sortingLayerName = "Fog";
                mr.sortingOrder = 999;
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        // Calculate how much the player moved since last frame
        Vector3 delta = player.transform.position - lastPlayerPos;

        // Apply the movement to the texture offset
        float offsetX = delta.x * scrollMultiplierX / 100;
        float offsetY = delta.y * scrollMultiplierY / 100;

        if (fogUpFront) { offsetX += Time.deltaTime * scrollMultiplierX / 200; }

        // Add the offset to current texture offset
        rend.material.mainTextureOffset += new Vector2(offsetX, offsetY);

        lastPlayerPos = player.transform.position; // store for next frame
    }
}
