using UnityEngine;

public class HidingSpot : InteractableObject<HidingSpotSO>
{
    [Header("Instance")]
    [SerializeField] private Transform _hidePoint; // where the player is teleported to
    [SerializeField] private Override<HidingVisibility> _visibility;

    public HidingVisibility Visibility => _visibility.Resolve(_data.Visibility);
    public Vector3 HidePosition => _hidePoint != null ? _hidePoint.position : transform.position;

    public override void Interact(PlayerInteractor interactor) {
        // Leaving is handled by the interactor, so this only runs when entering.
        if (interactor.Hiding.Enter(this))
            PlayUseSound();
    }

    public override void OnMouseHoverEnter(PlayerInteractor interactor) {
        Debug.Log($"Hover Over {_data.DisplayName}");
    }

    public override void OnMouseHoverExit(PlayerInteractor interactor) {
        Debug.Log($"Hover Exit {_data.DisplayName}");
    }

    public void OnPlayerExited() => PlayUseSound();
}