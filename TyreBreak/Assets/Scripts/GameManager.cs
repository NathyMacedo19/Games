using UnityEngine;

public enum RaceState { Planning, Racing, Won, Lost }

// Keeps the state of one level: planning, racing, won or lost; the timer; the valve caps.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public float timeLimit = 120f;      // seconds for the race
    public float starTimeLeft = 25f;    // finish with this much left for the time star
    public int totalCaps = 3;

    public RaceState State { get; private set; } = RaceState.Planning;
    public float TimeLeft { get; private set; }
    public int Caps { get; private set; }
    public int Swaps { get; set; }
    public string LoseReason { get; private set; } = "";

    public int Stars =>
        State != RaceState.Won ? 0
        : 1 + (TimeLeft >= starTimeLeft ? 1 : 0) + (Caps >= totalCaps ? 1 : 0);

    CarController car;

    void Awake()
    {
        Instance = this;
        TimeLeft = timeLimit;
    }

    void Update()
    {
        if (State != RaceState.Racing) return;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            Lose("Out of time");
        }
    }

    public void BeginRace(CarController raceCar)
    {
        car = raceCar;
        State = RaceState.Racing;
        TimeLeft = timeLimit;
    }

    public void CollectCap()
    {
        Caps++;
        Debug.Log("Valve cap " + Caps + " of " + totalCaps);
    }

    public void Win()
    {
        if (State != RaceState.Racing) return;
        State = RaceState.Won;
        MusicPlayer.StopMusic();
        SoundFX.Play("win");
        StopCar();
        Debug.Log("FINISH! Time left " + TimeLeft.ToString("0.0") + " s, caps " + Caps + "/" + totalCaps
                  + ", swaps " + Swaps + ", stars " + Stars);
    }

    public void Lose(string reason)
    {
        if (State != RaceState.Racing) return;
        State = RaceState.Lost;
        MusicPlayer.StopMusic();
        SoundFX.Play("lose");
        LoseReason = reason;
        StopCar();
        Debug.Log("LOST: " + reason);
    }

    void StopCar()
    {
        if (car == null) return;
        var rb = car.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        car.enabled = false;
    }
}
