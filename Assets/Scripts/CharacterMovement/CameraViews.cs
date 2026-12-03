using UnityEngine;

public class CameraViews : MonoBehaviour
{
	private Camera _camera;

	[SerializeField] private Transform _cameraView;

	private void Start()
	{
		_camera = Camera.main;	
	}

	private void LateUpdate()
	{
		_camera.transform.rotation = _cameraView.transform.rotation;
		_camera.transform.position = _cameraView.transform.position;
	}
}
