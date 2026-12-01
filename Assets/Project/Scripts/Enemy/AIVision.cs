using UnityEngine;

public class AIVision : MonoBehaviour
{
    [SerializeField] private Transform _viewTransform;
    [SerializeField] private LayerMask _obstructionMask;
    [Tooltip("Check interval in seconds (0.1 = 100ms, at 60FPS that's 1 check every 6 frames)")]
    [SerializeField, Min(0.02f)] private float _checkInterval = 0.1f;

    private float _nextCheckTime;
    private bool _canSeePlayer;

    // Stagger checks so all enemies don't evaluate on the same frame, keeping the interval constant + minimising the change of all enemies calling CanSeePlayer() on the same frame
    private void Awake() => _nextCheckTime = Time.time + Random.Range(0f, _checkInterval);

    public bool CanSeePlayer(PlayerHiding player, float sightRange, float fieldOfView) {
        if (player == null) {
            _canSeePlayer = false;
            return false;
        }

        if (Time.time >= _nextCheckTime) { // Check if its this enemy's time to check if player is in view
            _nextCheckTime = Time.time + _checkInterval;
            _canSeePlayer = CanSeeCheck(player, sightRange, fieldOfView);

            if (_canSeePlayer) player.ReportSeen(); // Call the player seen function in playerHiding.cs
        }

        return _canSeePlayer;
    }

    private bool CanSeeCheck(PlayerHiding player, float sightRange, float fieldOfView) {
        float range = sightRange * player.DetectionMultiplier;
        if (range <= 0f) return false; // Player is fully hidden

        Vector3 target = player.transform.position + Vector3.up * 0.5f;
        Vector3 offset = target - _viewTransform.position;
        if (offset.sqrMagnitude > range * range) return false; // Player is out of range

        if (Vector3.Angle(_viewTransform.forward, offset) > fieldOfView * 0.5f) return false; // Player is out of view

        return !Physics.Linecast(_viewTransform.position, target, _obstructionMask, QueryTriggerInteraction.Ignore); // return true if view is not obstructed
    }
}