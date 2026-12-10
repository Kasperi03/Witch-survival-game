using UnityEngine;

public class Player : MonoBehaviour
{
    EntityHealth _playerHealth;
    [SerializeField] Animator _animator;
    public bool _isDeath = false;

    private void OnEnable()
    {
        _playerHealth = GetComponent<EntityHealth>();
        _playerHealth.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        _playerHealth.OnDeath -= HandleDeath;
    }

    public void HandleDeath()
    {
        if (_isDeath) return;
        
        _isDeath = true;

        _animator.SetBool("isDeath", true);
        Invoke(nameof(GameOver), 2f);
    }
    void GameOver()
    {
        GameManager.Instance.GameOver();
    }
}
