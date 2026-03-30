using UnityEngine;

public class MoveToPoint : MonoBehaviour
{
    
    [SerializeField] private Transform AllPlacesPoint;
    [SerializeField] private Transform[] arrayPlaces;

    [SerializeField] private float _speed;
    [SerializeField] private int _index;

    private void Start()
    {
        arrayPlaces = new Transform[AllPlacesPoint.childCount];

        for (int i = 0; i < AllPlacesPoint.childCount; i++)
            arrayPlaces[i] = AllPlacesPoint.GetChild(i).GetComponent<Transform>();
    }
    public void Update()
    {
        var point = arrayPlaces[_index];
        transform.position = Vector3.MoveTowards(transform.position, point.position, _speed * Time.deltaTime);


        if (transform.position == point.position) NextPlaceTakerLogic();
    }
    public Vector3 NextPlaceTakerLogic()
    {
        _index++;

        if (_index == arrayPlaces.Length)
            _index = 0;

        var thisPointVector = arrayPlaces[_index].transform.position;
        transform.forward = thisPointVector - transform.position;

        return thisPointVector;
    }
}
