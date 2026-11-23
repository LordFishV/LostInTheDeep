using UnityEngine;

[CreateAssetMenu(menuName = "Enemies/Walker", fileName = "New Walker")]
public class WalkerSO : ScriptableObject
{
    [Header("Senses")]
    [SerializeField] private string _displayName;
    [SerializeField, Min(1f)] private float _sightRange = 12f;
    [SerializeField, Range(10f, 360f)] private float _fieldOfView = 110f;

    [Header("Movement")]
    [SerializeField] private float _patrolSpeed = 2f;
    [SerializeField] private float _chaseSpeed = 4.5f;
    [SerializeField] private float _chaseAcceleration = 8;
    [SerializeField] private float _chaseAnglerSpeed = 120;

    [Header("Behaviour")]
    [SerializeField, Min(0f)] private float _searchDuration = 4f;
    [SerializeField, Min(0f)] private float _chaseDuration = 2f;
    [SerializeField, Min(0f)] private float _attackRecharge = 2f;
    [SerializeField, Min(0.1f)] private float _catchRange = 1.2f;

    public string DisplayName => _displayName;
    public float SightRange => _sightRange;
    public float FieldOfView => _fieldOfView;
    public float PatrolSpeed => _patrolSpeed;
    public float ChaseSpeed => _chaseSpeed;
    public float SearchDuration => _searchDuration;
    public float ChaseDuration => _chaseDuration;
    public float AttackRecharge => _attackRecharge;
    public float CatchRange => _catchRange;
    public float ChaseAcceleration => _chaseAcceleration;
    public float ChaseAngularSpeed => _chaseAnglerSpeed;
}