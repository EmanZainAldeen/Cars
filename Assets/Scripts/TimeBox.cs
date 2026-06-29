using UnityEngine;

// Collectible box that adds race time.
public class TimeBox : MonoBehaviour
{
    public float bonusSeconds = 10f;
    void Update() { transform.Rotate(0, 90f * Time.deltaTime, 0); }
    void OnTriggerEnter(Collider other)
    {
        if (!other.GetComponentInParent<CarController>()) return;
        if (GameManager.Instance) GameManager.Instance.AddTime(bonusSeconds);
        Destroy(gameObject);
    }
}
