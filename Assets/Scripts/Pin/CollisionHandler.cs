using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] private MoreInformAnimation tooltip;
    [SerializeField] private BoxCollider2D _collider;

    private void OnMouseEnter()
    {
        tooltip.Show();
        _collider.enabled = true;
    }

    public void OnMouseExit()
    {
        tooltip.Hide();
        _collider.enabled = false;
    }
}
