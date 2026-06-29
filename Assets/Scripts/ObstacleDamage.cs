using UnityEngine;

// Rock obstacle that damages the car on collision.
public class ObstacleDamage : MonoBehaviour
{
    public int damage = 10;
    public float cooldown = 1f;
    float lastHit = -10f;
    void OnCollisionEnter(Collision collision)
    {
        if (Time.time - lastHit < cooldown) return;
        if (!collision.collider.GetComponentInParent<CarController>()) return;
        lastHit = Time.time;
        if (GameManager.Instance) GameManager.Instance.Damage(damage);
    }
}
