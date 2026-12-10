using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStaffController : MonoBehaviour
{
    [SerializeField] Projectile _projectile;
    [SerializeField] AudioClip _shootSound;
    [SerializeField] Transform _tip;
    [SerializeField] float _fireRate;
    [SerializeField] Player _player;
    [SerializeField] float _shotgunFireRate;
    [SerializeField] float _shotgunSpreadAngle;
    float _nextFireTime;
    float _nextShotgunFireTime;
    Vector2 _lookDirection;
    void Update()
    {
        if(Time.timeScale == 0f)
        {
            return;
        }
        if (_player._isDeath)
        {
            return;
        }
        setLookDirection();
        RotateStaff();

        if (Mouse.current.leftButton.isPressed && Time.time >= _nextFireTime)
        {
            _nextFireTime =  Time.time + 1f / _fireRate;
            Shoot();
        }

        if (Mouse.current.rightButton.isPressed && Time.time >= _nextShotgunFireTime)
        {
            _nextShotgunFireTime = Time.time + 1f / _shotgunFireRate;
            ShootShotgun();
        }
    }

    void RotateStaff()
    {
        float angle = Mathf.Atan2(_lookDirection.y, _lookDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void Shoot()
    {
        AudioManager.Instance.PlayAudio(_shootSound, AudioManager.SoundType.SFX, 0.4f, false);
        Projectile newProjectile = Instantiate(_projectile, _tip.position, Quaternion.identity);
        newProjectile.InitializeProjectile(_lookDirection);
    }

    void ShootShotgun()
    {
        AudioManager.Instance.PlayAudio(_shootSound, AudioManager.SoundType.SFX, 0.4f, false);

        ShootShotgunProjectile(-_shotgunSpreadAngle);
        ShootShotgunProjectile(0f);
        ShootShotgunProjectile(_shotgunSpreadAngle);
    }

    void ShootShotgunProjectile(float angle)
    {
        Vector2 direction = Quaternion.Euler(0, 0, angle) * _lookDirection;

        Projectile newProjectile = Instantiate(_projectile, _tip.position, Quaternion.identity);
        newProjectile.InitializeProjectile(direction);
    }

    void setLookDirection()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        _lookDirection = (mousePosition -(Vector2)transform.position).normalized;
    }
}
