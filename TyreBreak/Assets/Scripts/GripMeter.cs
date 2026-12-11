using UnityEngine;

public class GripMeter : MonoBehaviour
{
    public int maxSegments = 10;
    public float lossPerSecond = 2f;
    public float gainPerSecond = 1f;

    public float Grip { get; private set; }
    public bool IsEmpty => Grip <= 0f;

    private CarController car;

    void Start()
    {
        car = GetComponent<CarController>();
        Grip = maxSegments;
    }

    void Update()
    {
        if (car.OnRightTyre)
            Grip += gainPerSecond * Time.deltaTime;
        else
            Grip -= lossPerSecond * Time.deltaTime;

        Grip = Mathf.Clamp(Grip, 0f, maxSegments);
    }

    // Instant loss of grip, e.g. from nails.
    public void Damage(float amount)
    {
        Grip = Mathf.Clamp(Grip - amount, 0f, maxSegments);
    }
}
