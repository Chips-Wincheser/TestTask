using TMPro;
using UnityEngine;

public class PinInfo : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _name;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Pin _pin;
    [SerializeField] private int _limit=999;
    [SerializeField] private bool _isTextCutOff;

    private void Start()
    {
        ShowInfo();
    }

    public void ShowInfo()
    {
        if (_pin.Name != null || _pin.Description != null)
        {
            _name.text = _pin.Name;
            _text.text = _pin.Description;
        }

        if (_text.text.Length > _limit && _isTextCutOff)
        {
            string truncated = _text.text.Substring(0, _limit) + "...";
            _text.text = truncated;
        }
    }
}
