using UnityEngine;

public class MoveToPoint : MonoBehaviour
{
    [SerializeField] private Transform _pathRoot;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _rotationSpeed = 5f;

    private Transform[] _waypoints;
    private int _currentIndex = 0;

    private void Start()
    {
        if (_pathRoot == null || _pathRoot.childCount == 0)
        {
            Debug.LogError("Маршрут не назначен или пуст!");
            enabled = false;
            return;
        }

        _waypoints = new Transform[_pathRoot.childCount];

        for (int i = 0; i < _waypoints.Length; i++)
            _waypoints[i] = _pathRoot.GetChild(i);
    }
    public void Update()
    {
        MoveAndRotate();
    }

    private void MoveAndRotate()
    {
        Transform targetPoint = _waypoints[_currentIndex];

        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, _speed * Time.deltaTime);

        Vector3 direction = targetPoint.position - transform.position;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.001f)
        {
            SetNextIndex();
        }
    }

    private void SetNextIndex()
    {
        _currentIndex = (_currentIndex + 1) % _waypoints.Length;
    }
}
