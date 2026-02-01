using System.IO;
using System.Collections.Generic;
using UnityEngine;

public class PinSaveSystem : MonoBehaviour
{
    private static string savePath = Path.Combine(Application.persistentDataPath, "pins.json");

    public static void Save(List<Pin> pins)
    {
        List<PinData> dataList = new List<PinData>();

        foreach (var pin in pins)
        {
            dataList.Add(pin.ToData());
        }

        PinsContainer container = new PinsContainer { pins = dataList };
        string json = JsonUtility.ToJson(container, true);
        File.WriteAllText(savePath, json);
    }

    public static List<PinData> Load()
    {
        if (!File.Exists(savePath))
            return new List<PinData>();

        string json = File.ReadAllText(savePath);
        PinsContainer container = JsonUtility.FromJson<PinsContainer>(json);

        return container.pins ?? new List<PinData>();
    }
}
