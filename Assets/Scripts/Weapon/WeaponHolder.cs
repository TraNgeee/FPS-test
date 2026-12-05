using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
	[SerializeField] private Vector3 _offset;
	[SerializeField] private Transform _pivot;
	private Transform _transform;

	private void Start()
	{
		_transform = GetComponent<Transform>();
	}
	private void Update()
	{

	}
}
