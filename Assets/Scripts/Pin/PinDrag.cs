using UnityEngine;

public class PinDrag : MonoBehaviour
{
    [SerializeField] private float _holdTime = 0.5f;

    private bool _isHolding;
    private bool _isDragging;
    private float _holdTimer;

    private Vector3 _offset;
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void OnMouseDown()
    {
        _isHolding = true;
        _holdTimer = 0f;

        _offset = transform.position - GetMouseWorldPos();
    }

    private void OnMouseUp()
    {
        _isHolding = false;
        _isDragging = false;
        _holdTimer = 0f;
    }

    private void Update()
    {
        if (!_isHolding)
            return;

        _holdTimer += Time.deltaTime;

        if (!_isDragging && _holdTimer >= _holdTime)
        {
            _isDragging = true;
        }

        if (_isDragging)
        {
            transform.position = GetMouseWorldPos() + _offset;
        }
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(_camera.transform.position.z);
        return _camera.ScreenToWorldPoint(mousePos);
    }
}
