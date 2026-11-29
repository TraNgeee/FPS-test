using UnityEngine;

[RequireComponent (typeof (CharacterController))]
public class CharacterMovement : MonoBehaviour, IControllable
{
	private CharacterController _characterController;
	private Vector3 _movePosition;
	private float _velocityY;
	private Transform _transform;

	[SerializeField] private float _speed;
	[SerializeField] private float _jumpForce;
	[SerializeField] private float _gravityForce;

	private void Awake()
	{
		_transform = transform;
		_characterController = GetComponent<CharacterController>();
	}

	private void Update()
	{
		UseGravity();
		ApplyMove();
	}

	private void UseGravity()
	{
		if (_characterController.isGrounded && _velocityY < 0)
		{
			_velocityY = -2f;
		}
		else
		{
			_velocityY -= _gravityForce * _gravityForce * Time.deltaTime;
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
			_velocityY = _jumpForce;
		}
	}
}
