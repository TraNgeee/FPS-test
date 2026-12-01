using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Weapon))]
public class WeaponController : MonoBehaviour
{
	private Weapon _weapom;
	private GameInput _gameInput;
	
	
	private void Awake()
	{
		_gameInput = new GameInput();
		_gameInput.Enable();
		_weapom = GetComponent<Weapon>();
	}

	private void OnEnable()
	{
		_gameInput.CharacterControll.FirstAttack.performed += Shoot;
		_gameInput.CharacterControll.Reload.performed += Reload;
	}

	private void OnDisable()
	{
		_gameInput.CharacterControll.FirstAttack.performed -= Shoot;
		_gameInput.CharacterControll.Reload.performed -= Reload;
		_gameInput.Disable();
	}
	private void Shoot(InputAction.CallbackContext context)
	{
		_weapom.Shoot();
	}

	private void Reload(InputAction.CallbackContext context)
	{
		_weapom.TryReload();
	}
}
