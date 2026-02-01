using UnityEngine;

public class ButtonBack : ButtonBase
{
    [SerializeField] private Canvas _menu;
    [SerializeField] private PinInfo _pinInfo;

    protected override void HandleButtonClick()
    {
        _menu.gameObject.SetActive(false);
        _pinInfo.ShowInfo();
    }
}
