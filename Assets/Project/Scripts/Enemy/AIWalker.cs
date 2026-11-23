using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.Experimental.GraphView.GraphView;

[RequireComponent(typeof(NavMeshAgent), typeof(AIVision))]
public class AIWalker : MonoBehaviour
{
    private enum State { Idle, Patrol, Chase, Search, Caught, Finished }

    [SerializeField] private WalkerSO _data;
    [SerializeField] private PlayerHiding _playerHiding;
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private Transform[] _patrolPoints;
    [SerializeField, Min(0f)] private float _waitAtPoint = 1.5f;

    private NavMeshAgent _agent;
    private AIVision _vision;
    private State _state;
    private int _patrolIndex;
    private float _timer;
    private Vector3 _lastKnownPosition;
    private bool _seesPlayer;

    private void Awake() {
        _agent = GetComponent<NavMeshAgent>();
        _vision = GetComponent<AIVision>();
    }

    private void Start() => EnterPatrol();

    private void Update() {
        if (_state is State.Finished) return;

        _seesPlayer = _vision.CanSeePlayer(_playerHiding, _data.SightRange, _data.FieldOfView);

        // Automaticaly sets the desired function call based on enemy state every frame.
        switch (_state) {
            case State.Idle : UpdateListen(); break;
            case State.Patrol: UpdatePatrol(); break;
            case State.Chase: UpdateChase(); break;
            case State.Search: UpdateSearch(); break;
            case State.Caught: UpdateCaught(); break;
        }
    }

    private void UpdateListen() {
        if (_seesPlayer) {
            EnterChase();
            return;
        }

    }

    private void UpdatePatrol() {
        if (_seesPlayer) {
            EnterChase();
            return;
        }
        if (_patrolPoints.Length == 0 || _agent.pathPending) return;

        if (_agent.remainingDistance <= _agent.stoppingDistance) {
            _timer += Time.deltaTime;
            if (_timer >= _waitAtPoint * Random.Range(0, 1)) {
                _patrolIndex = (_patrolIndex + 1) % _patrolPoints.Length;
                _agent.SetDestination(_patrolPoints[_patrolIndex].position);
                _timer = 0f;
            }
        }
    }

    private void UpdateChase()
    {
        HidingSpot spot = _playerHiding.CurrentSpot;

        if (_seesPlayer) {
            _timer = 0f;
        } else { // Set timer till chase ends
            _timer += Time.deltaTime;
            if (_timer >= _data.ChaseDuration) {
                EnterSearch();
                return;
            }
        }

        // Check if player can be tracked
        bool canTrack = _seesPlayer || !_playerHiding.IsHidden;

        if (canTrack) {
            _lastKnownPosition = spot != null ? spot.HidePosition : _playerHiding.transform.position;
            _agent.SetDestination(_lastKnownPosition); // Move to the players last known position

            Vector3 toPlayer = _playerHiding.transform.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude <= _data.CatchRange * _data.CatchRange)
                EnterCaught(); // If has reached the player
        }
        else if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance) {
            EnterSearch(); // If not reached the player
        }
    }

    private void UpdateSearch() {
        if (_seesPlayer) {
            EnterChase();
            return;
        }

        _timer += Time.deltaTime;
        if (_timer >= _data.SearchDuration) EnterPatrol();
    }

    private void UpdateCaught() {   
        _timer += Time.deltaTime;
        if (_timer >= _data.AttackRecharge)
            EnterChase();
    }

    private void EnterListen() {
        _state = State.Idle;
        _agent.speed = 0f;
    }

    private void EnterPatrol() {
        _state = State.Patrol;
        _agent.speed = _data.PatrolSpeed;
        _timer = 0f;
        if (_patrolPoints.Length > 0)
            _agent.SetDestination(_patrolPoints[_patrolIndex].position);
    }

    private void EnterChase() {
        _state = State.Chase;
        _timer = 0f;
        _agent.isStopped = false; // undo EnterCaught
        _agent.speed = _data.ChaseSpeed;
    }

    private void EnterSearch() {
        Debug.Log($"EnterSearch from {_state}, timer {_timer}", this);
        _state = State.Search;
        _timer = 0f;
        _agent.SetDestination(_lastKnownPosition); // Move to players last known location
    }

    private void EnterCaught() {
        _state = State.Caught;
        _timer = 0f;
        _agent.isStopped = true;
        _agent.velocity = Vector3.zero;

        _playerHealth.Damage();

        if (_playerHealth.IsDead)
            _state = State.Finished; // the Died event handles the fail state
    }

    private void OnCaughtPlayer() {
        if (_playerHealth.Health < 1) {
            Debug.Log($"Player killed by {_data.DisplayName}."); // Hook fail state
        } else {
            Debug.Log($"Player caught by {_data.DisplayName}.");
            _playerHealth.Damage();

            _timer += Time.deltaTime;
            if (_timer >= _data.AttackRecharge)
                EnterChase();
        }
    }
}