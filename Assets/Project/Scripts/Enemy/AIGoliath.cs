using System;
using System.Collections;
using UnityEngine;

public class AIGoliath : MonoBehaviour
{
    /// <summary>The Player hiding script set on the player character</summary>
    [SerializeField] private PlayerHiding _playerHiding;
    /// <summary>The points that it will roam around to.</summary>
    [SerializeField] private Transform[] _routePoints;
    /// <summary>The speed that it will move from one point to another</summary>
    [SerializeField, Min(0.1f)] private float _speed = 12f;
    /// <summary>A randomized time it will wait for before warning the player. x and y are the min and max times.</summary>
    [SerializeField, Min(0f)] private Vector2 _waitRange = new Vector2(20f, 45f);
    /// <summary>The radius that the enemy can spot the player in.</summary>
    [SerializeField, Min(1f)] private float _threatRadius = 25f;
    /// <summary>The time before the it starts moving to the next route point.</summary>
    [SerializeField, Min(0f)] private float _warningTime = 6f;

    public event Action Approaching; // hook up audio, screen shake, a warning cue

    private bool _isMoving; // 

    private IEnumerator Start() {
        transform.position = _routePoints[0].position;

        while (true) {
            yield return new WaitForSeconds(UnityEngine.Random.Range(_waitRange.x, _waitRange.y));

            Approaching?.Invoke();
            yield return new WaitForSeconds(_warningTime);

            // Alternate direction so it doesn't always travel the same way.
            yield return MoveToLocation(_routePoints[_routePoints.Length - 1].position);
            yield return new WaitForSeconds(UnityEngine.Random.Range(_waitRange.x, _waitRange.y));
            Approaching?.Invoke();
            yield return new WaitForSeconds(_warningTime);
            yield return MoveToLocation(_routePoints[0].position);
        }
    }

    /// <summary>Move to a spacific location set in the _routePoints array</summary>
    /// <param name="destination">The exact location of the desired destination</param>
    private IEnumerator MoveToLocation(Vector3 destination) {
        _isMoving = true;
        while ((transform.position - destination).sqrMagnitude > 0.25f) { // keep looping if 0.5 units away from destination.
            transform.position = Vector3.MoveTowards(transform.position, destination, _speed * Time.deltaTime);
            CheckPlayer();
            yield return null;
        }
        _isMoving = false;
    }

    /// <summary>Check if the player is within _threatRadius. If player is hiden _threatRadius is shrunk down</summary>
    private void CheckPlayer() {
        // Players who are fully hiden are safe, however can still be caught up close when partially visible.
        float radius = _threatRadius * _playerHiding.DetectionMultiplier;
        Vector3 offset = _playerHiding.transform.position - transform.position;
        offset.y = 0f; // top-down: ignore height

        if (offset.sqrMagnitude <= radius * radius)
            Debug.Log("Player caught by the Goliath."); // Hook player fail state
    }
}