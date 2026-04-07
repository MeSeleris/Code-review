using System.Collections;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _target;
    [SerializeField] private float _fireRate = 1f;
    [SerializeField] private float _bulletSpeed = 20f;

    private void Start()
    {
        if (_target != null)
            StartCoroutine(ShootingRoutine());
    }

    private IEnumerator ShootingRoutine()
    {
        var wait = new WaitForSeconds(_fireRate);

        while (enabled)
        {
            ShootProjectile();
            yield return wait;
        }
    }

    private void ShootProjectile()
    {
        Vector3 direction = (_target.position - transform.position).normalized;
       
        Quaternion rotation = Quaternion.LookRotation(direction);
        GameObject newBullet = Instantiate(_bulletPrefab, transform.position + direction * 1.5f, rotation);

        if (newBullet.TryGetComponent(out Rigidbody rb))
        {
            rb.linearVelocity = direction * _bulletSpeed;
        }
    }
}
