using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterControll : MonoBehaviour
{
	private IControllable _controllable;
	private GameInput _gameInput;

	private void Awake()
	{
		_controllable = GetComponent<IControllable>();
		_gameInput = new GameInput();
		_gameInput.Enable();
	}

	private void Update()
	{
		ReadMove();
	}

	private void OnEnable()
	{
		_gameInput.CharacterControll.Jump.performed += JumpPerform;
	}

	private void OnDisable()
	{
		_gameInput.CharacterControll.Jump.performed -= JumpPerform;
		_gameInput.Disable();
	}

	private void JumpPerform(InputAction.CallbackContext context)
	{
		_controllable.Jump();
	}

	private void ReadMove()
	{
		Vector2 direction = _gameInput.CharacterControll.Move.ReadValue<Vector2>();
		_controllable.Move(direction);
	}
}
