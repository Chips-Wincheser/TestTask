using System.Collections.Generic;
using UnityEngine;

public class PinPool : Pool<Pin> 
{
    public void SavePins()
    {
        PinSaveSystem.Save(_activeObjects);
    }

    public void LoadPins(Transform mapTransform)
    {
        List<PinData> loaded = PinSaveSystem.Load();

        foreach (var data in loaded)
        {
            Pin pin = GetObject();
            pin.gameObject.SetActive(true);
            pin.FromData(data);

            pin.transform.SetParent(mapTransform, false);

            pin.LoadImage();

            pin.OnRequestDeleted += HandlePinDelete;
        }
    }

    private void HandlePinDelete(Pin pin)
    {
        if (_activeObjects.Contains(pin))
            _activeObjects.Remove(pin);

        PutObject(pin);
    }
}