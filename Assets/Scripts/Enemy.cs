using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] AudioClip _deathSound;
    NavMeshAgent _agent;
    GameObject _target;

    EntityHealth _entityHealth;

    void Start()
    {
        _target = GameObject.FindGameObjectWithTag("Player");

        _entityHealth.OnDeath += DestroyEnemy;
    }

    void Awake()
    {
        _entityHealth = GetComponent<EntityHealth>();

        _agent = GetComponent<NavMeshAgent>();
        _agent.updateRotation = false;
    }

    void Update()
    {
        _agent.SetDestination(_target.transform.position);
    }
    public void DestroyEnemy()
    {
        AudioManager.Instance.PlayAudio(_deathSound, AudioManager.SoundType.SFX, 1.0f, false);
        Destroy(gameObject);
    }
}
