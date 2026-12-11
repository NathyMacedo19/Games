using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public CarController car;
    public GripMeter grip;

    public Image tyreIcon;
    public Sprite slickIcon;
    public Sprite offroadIcon;
    public Sprite wetIcon;

    public Slider gripBar;
    public Image gripFill;
    public Color gripOk = new Color(0.42f, 0.75f, 0.31f);
    public Color gripLow = new Color(0.85f, 0.28f, 0.25f);

    void Update()
    {
        if (car.currentTyre == TyreType.Slick) tyreIcon.sprite = slickIcon;
        else if (car.currentTyre == TyreType.Offroad) tyreIcon.sprite = offroadIcon;
        else tyreIcon.sprite = wetIcon;

        gripBar.value = grip.Grip;
        gripFill.color = grip.Grip <= 3f ? gripLow : gripOk;
    }
}