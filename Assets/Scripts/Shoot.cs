using System.Collections;
using UnityEngine;

public class Shoot : MonoBehaviour
{  
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Transform ObjectToShoot;
    [SerializeField] private float _timeWaitShooting;
    [SerializeField] private float number;

    void Start()
    {
        StartCoroutine(ShootingCorutine());
    }

    IEnumerator ShootingCorutine()
    {
        while (enabled)
        {
            var shootDirection = (ObjectToShoot.position - transform.position).normalized;
            var NewBullet = Instantiate(_prefab, transform.position + shootDirection, Quaternion.identity);

            NewBullet.GetComponent<Rigidbody>().transform.up = shootDirection;
            NewBullet.GetComponent<Rigidbody>().angularVelocity = shootDirection * number;

            yield return new WaitForSeconds(_timeWaitShooting);
        }
    }
}
