using Unity.Android.Gradle.Manifest;
using UnityEngine;

[RequireComponent (typeof (CharacterController))]
public class CharacterMovement : MonoBehaviour, IControllable
{
	private CharacterController _characterController;
	private Vector3 _movePosition;
	private float _velocityY;

	private Transform _transform;

	[Header("Movement")]
	[SerializeField] private float _speed;

	[Header("Jumping")]
	[Tooltip("Высота прыжка в метрах")]
	[SerializeField] private float _jumpHeight = 1.5f;

	[Tooltip("Время подъема до пика прыжка (в секундах)")]
	[SerializeField] private float _timeToApex = 0.35f;

	[Tooltip("Множитель гравитации при падении (делает падение быстрее подъема)")]
	[SerializeField] private float _fallMultiplier = 2f;

	private float _gravity;
	private float _jumpVelocity;

	private void Awake()
	{
		_transform = transform;
		_characterController = GetComponent<CharacterController>();

		CalculateJumpPhysics();
	}

	private void Update()
	{
		UseGravity();
		ApplyMove();
	}
	private void OnValidate()
	{
		CalculateJumpPhysics();
	}
	private void CalculateJumpPhysics()
	{
		_jumpVelocity = (2f * _jumpHeight) / _timeToApex;

		_gravity = (2f * _jumpHeight) / (_timeToApex * _timeToApex);
	}
	private void UseGravity()
	{
		if (_characterController.isGrounded && _velocityY < 0)
		{
			_velocityY = -2f;
		}
		else
		{
			float currentGravity = _gravity;

			if (_velocityY < 0) 
			{
				currentGravity *= _fallMultiplier; 
			}

			_velocityY -= currentGravity * Time.deltaTime;
		}
	}

	private void ApplyMove()
	{
		Vector3 direction = (_movePosition.x * _transform.right + _movePosition.y * _transform.forward) + new Vector3(0, _velocityY, 0);
		_characterController.Move(direction * Time.deltaTime);
	}

	public void Move(Vector2 direction)
	{
		_movePosition = direction.normalized * _speed;
	}

	public void Jump()
	{
		if (_characterController.isGrounded)
		{
			_velocityY = _jumpVelocity;
		}
	}
}
