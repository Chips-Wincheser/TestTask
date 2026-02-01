using TMPro;
using UnityEngine;

public class PinEditorButton : ButtonBase
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_InputField descriptionInput;
    [SerializeField] private Pin _pin;
    [SerializeField] private PinInfo _showInfo;

    protected override void HandleButtonClick()
    {
        string name = nameInput.text;
        string description = descriptionInput.text;

        _pin.SetText(name,description);
    }
}
