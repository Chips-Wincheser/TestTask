using UnityEngine;

public class MapPin : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private PinPool _pinPool;

    private void Update()
    {
        Vector3 mouseWorldBefore = _camera.ScreenToWorldPoint(Input.mousePosition);

        if(Input.GetMouseButtonDown(1))
        {
            Pin pin = _pinPool.GetObject();
            pin.transform.position = new Vector3(mouseWorldBefore.x, mouseWorldBefore.y, 0);
        }
    }
}
