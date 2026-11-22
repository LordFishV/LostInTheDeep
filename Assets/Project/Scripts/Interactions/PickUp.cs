using UnityEngine;

public class PickUp : InteractableObject<PickUpSO>
{
    public override void Interact(PlayerInteractor interactor) {
        Debug.Log($"Picked up {_data.DisplayName}"); // inventory goes here later
        Destroy(gameObject);
    }

    public override void OnMouseHoverEnter(PlayerInteractor interactor) {
        Debug.Log($"Hover Over {_data.DisplayName}");
    }

    public override void OnMouseHoverExit(PlayerInteractor interactor) {
        Debug.Log($"Hover Exit {_data.DisplayName}");
    }
}