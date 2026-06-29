using UnityEngine;

// Scrolls water texture to create simple animated water.
public class WaterMovement : MonoBehaviour
{
    public Vector2 speed = new Vector2(0.03f, 0.02f);
    Renderer r;
    void Start() { r = GetComponent<Renderer>(); }
    void Update() { if (r && r.material) r.material.mainTextureOffset += speed * Time.deltaTime; }
}
