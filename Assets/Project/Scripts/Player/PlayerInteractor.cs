using System;
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private LayerMask _interactionMask;
    [SerializeField] private float _interactRange = 2f;
    [SerializeField, Range(-1f, 1f)] private float _minimumFacingAlignment = 0.5f; // 0.5 is roughly 60 degrees either side
    [SerializeField] private PlayerWallet _wallet;
    public PlayerWallet Wallet => _wallet;
    private readonly Collider[] _nearbyColliders = new Collider[16];

    public IChargeable Gear { get; private set; }
    public PlayerHiding Hiding { get; private set; }

    private PlayerInputs _inputs;
    private IInteractable _lastTarget;

    private void Awake() {
        Gear = GetComponentInParent<IChargeable>();
        Hiding = GetComponentInParent<PlayerHiding>();
    }

    /// <summary>Located in the main player loop updated every frame but only passes through when player is pressing the interact key</summary>
    /// <param name="inputs">The player inputs to pass into this function</param>
    public void UpdateInteractor(PlayerInputs inputs) {
        if (Hiding.IsHidden) {
            SetHoverTarget(null);
            if (inputs.Interact) Hiding.Exit();
            return;
        }

        IInteractable target = FindBestTarget();
        SetHoverTarget(target);

        if (target != null && inputs.Interact)
            target.Interact(this);
    }

    private void SetHoverTarget(IInteractable target) {
        if (ReferenceEquals(target, _lastTarget)) return;

        if (IsAlive(_lastTarget))
            _lastTarget.OnMouseHoverExit(this);

        _lastTarget = target;

        if (target != null)
            target.OnMouseHoverEnter(this);
    }

    // Interfaces bypass Unity's overloaded null check, so test the underlying object.
    private static bool IsAlive(IInteractable target) =>
        target is UnityEngine.Object unityObject ? unityObject != null : target != null;


    /// <summary>When player can interact call this function</summary>
    private IInteractable FindBestTarget() {
        Vector3 origin = transform.position;
        Vector3 facingDirection = transform.forward;
        facingDirection.y = 0f;
        facingDirection.Normalize();

        int colliderCount = Physics.OverlapSphereNonAlloc(origin, _interactRange, _nearbyColliders,
                                                          _interactionMask, QueryTriggerInteraction.Collide);

        IInteractable bestTarget = null;
        float bestSquaredDistance = float.MaxValue;

        for (int i = 0; i < colliderCount; i++) {
            Collider nearbyCollider = _nearbyColliders[i];
            Vector3 offsetToTarget = nearbyCollider.transform.position - origin;
            offsetToTarget.y = 0f; // top-down: ignore height

            float squaredDistance = offsetToTarget.sqrMagnitude;
            if (squaredDistance >= bestSquaredDistance) continue;

            // Directly on top of the player counts as "in front"
            Vector3 directionToTarget = squaredDistance > 0.0001f
                ? offsetToTarget / Mathf.Sqrt(squaredDistance)
                : facingDirection;

            if (Vector3.Dot(facingDirection, directionToTarget) < _minimumFacingAlignment) continue;

            if (nearbyCollider.GetComponentInParent<IInteractable>() is IInteractable candidate) {
                bestTarget = candidate;
                bestSquaredDistance = squaredDistance;
            }
        }

        return bestTarget;
    }

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    private static void Log(string message) => Debug.Log(message);
}