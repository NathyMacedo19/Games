using UnityEngine;

// The finish flag: crossing it wins the level.
public class FinishLine : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<CarController>() == null) return;
        if (GameManager.Instance != null) GameManager.Instance.Win();
    }
}
