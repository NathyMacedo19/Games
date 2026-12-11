using UnityEngine;

public enum SlotState { Empty, Ramp, Bridge }

// One slot over a gap or river. The player clicks it during planning to choose a piece.
public class PieceSlot : MonoBehaviour
{
    public int gapFrom;
    public int gapTo;
    public float top;            // y of the road the car drives on beside the gap
    public SlotState state = SlotState.Empty;

    public SpriteRenderer icon;
    public Sprite emptySprite;
    public Sprite rampSprite;
    public Sprite bridgeSprite;

    public void SetState(SlotState newState)
    {
        state = newState;
        if (icon == null) return;
        icon.sprite = state == SlotState.Ramp ? rampSprite
                    : state == SlotState.Bridge ? bridgeSprite
                    : emptySprite;
    }
}
