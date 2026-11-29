using System;
using UnityEngine;

public class ViewRotation : MonoBehaviour, ILooking
{
	private Transform _body;
	private Transform _head;

	private float _currentRotationX = 0f;

	[SerializeField] private float _maxAngleY;
	[SerializeField] private float _minAngleY;

	[SerializeField] private float _sensitivity;

	private void Awake()
	{
		if (transform.parent != null)
		{
			_body = transform.parent;
		}
		else
		{
			Debug.LogWarning($"У {this} нет родителя!");
			throw new Exception($"Нужен родитель на объекте с скриптом {this}");
		}

		_head = transform;

		Cursor.lockState = CursorLockMode.Locked;
	}

	public void Rotate(Vector2 mouseInput)
	{
		float mouseX = mouseInput.x * _sensitivity;
		_body.Rotate(Vector3.up, mouseX);

		float mouseY = mouseInput.y * _sensitivity;

		_currentRotationX -= mouseY;

		_currentRotationX = Mathf.Clamp(_currentRotationX, _minAngleY, _maxAngleY);
		_head.localRotation = Quaternion.Euler(_currentRotationX, 0f, 0f);
	}	
}
