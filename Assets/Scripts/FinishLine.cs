using UnityEngine;

// Finish trigger: crossing it wins the game.
public class FinishLine : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CarController>() && GameManager.Instance) GameManager.Instance.Win();
    }
}
