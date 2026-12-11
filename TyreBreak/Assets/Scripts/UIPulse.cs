using UnityEngine;
using UnityEngine.UI;

// Grows and shrinks gently.
public class UIPulse : MonoBehaviour
{
    public float amount = 0.05f;  // 0.05 = 5 % bigger at the peak
    public float speed = 2f;

    void Update()
    {
        float s = 1f + Mathf.Sin(Time.unscaledTime * speed) * amount;
        transform.localScale = new Vector3(s, s, 1f);
    }
}
