using UnityEngine;

public class GameLoader : MonoBehaviour
{
    [SerializeField] private PinPool pinPool;
    [SerializeField] private Transform mapTransform;

    void Start()
    {
        pinPool.LoadPins(mapTransform);
    }
}
