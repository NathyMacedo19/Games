using UnityEngine;

// A ramp placed in a slot. Only the Slick tyre is fast enough to clear the gap:
// with Slick the car is launched; with any other tyre it rolls off the end and falls.
public class Ramp : MonoBehaviour
{
    public Vector2 launchVelocity = new Vector2(12f, 9f);

    void OnCollisionEnter2D(Collision2D collision)
    {
        CarController car = collision.collider.GetComponent<CarController>();
        if (car == null) return;

        if (car.currentTyre == TyreType.Slick)
            { car.Launch(launchVelocity); SoundFX.Play("jump"); }
        else
            Debug.Log("Too slow for the ramp: Slick tyre needed.");
    }
}
