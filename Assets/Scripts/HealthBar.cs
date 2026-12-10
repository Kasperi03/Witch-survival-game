using UnityEngine.UI;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Image _hpBarFill;
    [SerializeField] EntityHealth _playerHealth;

    public void OnHealthChanged(float currentHealth, float maxHealth)
    {
        _hpBarFill.fillAmount = currentHealth / maxHealth;
    }

    void OnEnable()
    {
        _playerHealth.OnHealtChanged += OnHealthChanged;
    }

    void OnDisable()
    {
        _playerHealth.OnHealtChanged -= OnHealthChanged;
    }
}
