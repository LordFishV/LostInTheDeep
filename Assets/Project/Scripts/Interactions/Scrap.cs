using UnityEngine;

public class Scrap : InteractableObject<ScrapSO>
{
    public override void Interact(PlayerInteractor interactor) {
        if (!interactor.Wallet.TryAddScrap(_data.InteractAudioClip)) {
            Debug.Log("Scrap storage is full.");
            return; // leave the pickup in the world
        }

        Destroy(gameObject);
    }

    public override void OnMouseHoverEnter(PlayerInteractor interactor) {
        Debug.Log($"Hover Over {_data.DisplayName}");
    }

    public override void OnMouseHoverExit(PlayerInteractor interactor) {
        Debug.Log($"Hover Exit {_data.DisplayName}");
    }
}
