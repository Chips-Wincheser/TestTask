using UnityEngine;

public class EditButton : ButtonBase
{
    [SerializeField] private GameObject _editMenu;

    protected override void HandleButtonClick()
    {
        _editMenu.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
}
