using UnityEngine;

public class ButtonSave : ButtonBase
{
    [SerializeField] private PinPool _pinPool;

    protected override void HandleButtonClick()
    {
        _pinPool.SavePins();
    }
}
