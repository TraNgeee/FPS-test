using UnityEngine;

[RequireComponent (typeof (CharacterController))]
public class CharacterMovement : MonoBehaviour, IControllable
{
	private CharacterController _characterController;
	private Vector3 _movePosition;
	private float _velocityY;

	[SerializeField] private float _speed;
	[SerializeField] private float _jumpForce;
	[SerializeField] private float _gravityForce;

	private void Awake()
	{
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
		Vector3 direction = new Vector3(_movePosition.x, _velocityY, _movePosition.y) * Time.deltaTime;
		_characterController.Move(direction);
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
