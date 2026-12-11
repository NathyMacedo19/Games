using UnityEngine;

// Valve cap: optional pick-up, counts towards the third star.
public class ValveCap : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<CarController>() == null) return;
        if (GameManager.Instance != null) GameManager.Instance.CollectCap();
        SoundFX.Play("cap");
        gameObject.SetActive(false);
    }
}
