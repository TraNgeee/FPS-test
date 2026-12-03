using UnityEngine;

public class ViewControll : MonoBehaviour
{
	private ILooking _view;
	private GameInput _gameInput;

	private void Awake()
	{
		_view = GetComponent<ILooking>();
		if (_view == null)
		{
			Debug.LogWarning("Объект ILooking отсутсвует. Вращения камеры не будет");
		}

		_gameInput = new GameInput();
	}

	private void OnEnable()
	{
		_gameInput.Enable();
	}

	private void OnDisable()
	{
		_gameInput.Disable();
	}

	private void Update()
	{
		ReadLook();
	}
	private void ReadLook()
	{
		Vector2 difference = _gameInput.CharacterControll.Look.ReadValue<Vector2>();
		_view.Rotate(difference);
	}
}
