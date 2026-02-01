using UnityEngine;
using UnityEngine.UI;

public class ButtonFinishEdited : ButtonBase
{
    [SerializeField] private GameObject _editMenu;
    [SerializeField] private Button _editButton;

    [SerializeField] private string _name; 
    [SerializeField] private string _text;

    protected override void HandleButtonClick()
    {
        _editMenu.gameObject.SetActive(false);
        _editButton.gameObject.SetActive(true);
    }
}
