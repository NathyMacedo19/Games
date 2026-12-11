using UnityEngine;

// Nails take away grip unless the car is on Off-road tyres.
public class Nails : MonoBehaviour
{
    public float gripDamage = 3f;

    void OnTriggerEnter2D(Collider2D other)
    {
        CarController car = other.GetComponent<CarController>();
        if (car == null) return;
        if (car.currentTyre == TyreType.Offroad)
        {
            Debug.Log("Off-road tyres: the nails do no harm.");
            SoundFX.Play("nails_safe");
            return;
        }
        GripMeter grip = other.GetComponent<GripMeter>();
        if (grip != null) grip.Damage(gripDamage);
        SoundFX.Play("nails");
        Debug.Log("Nails! Grip -" + gripDamage);
    }
}
