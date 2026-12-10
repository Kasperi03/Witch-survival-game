using System;
using UnityEngine;

public class EntityHealth : MonoBehaviour
{
    [SerializeField] float _maxHealth;
    [SerializeField] float _currentHealth;
    [SerializeField] float _healthRegen;

    public Action OnDeath;
    public Action<float, float> OnHealtChanged;
    void Awake()
{
    _currentHealth = _maxHealth;
}
    void Start()
    {
        InvokeRepeating(nameof(HandelHealthRegen), 1f, 1f);
    }
    public void LoseHealth(float healthLost)
    {
        _currentHealth -= healthLost;
        OnHealtChanged?.Invoke(Mathf.Clamp(_currentHealth, 0, _maxHealth), _maxHealth);

        if(_currentHealth <= 0)
        {
            Death();
        }
    }
    public void Death()
    {
        OnDeath?.Invoke();
    }
    void HandelHealthRegen()
    {
        _currentHealth = Mathf.Clamp(_currentHealth + _maxHealth * _healthRegen, 0, _maxHealth);
        OnHealtChanged?.Invoke(_currentHealth, _maxHealth);
    }
}
