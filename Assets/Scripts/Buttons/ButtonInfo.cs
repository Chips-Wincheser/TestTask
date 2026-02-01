using UnityEngine;

public class ButtonInfo : ButtonBase
{
    [SerializeField] private Canvas _infoMenu;

    protected override void HandleButtonClick()
    {
        _infoMenu.gameObject.SetActive(true);
    }
}
