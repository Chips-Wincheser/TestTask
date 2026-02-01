using UnityEngine;

public class ButtonDetelePin : ButtonBase
{
    [SerializeField] private Pin _pin;

    protected override void HandleButtonClick()
    {
        _pin.RequestDelete();
    }
}
