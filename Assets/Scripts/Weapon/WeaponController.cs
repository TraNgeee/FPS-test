using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
	[SerializeField] private List<Weapon> _weapons;
	private Transform _weaponHolder;
	private Weapon _currentWeapon;
	private int _weaponIndex;
	private bool _isShooting = false;

	private GameInput _gameInput;
		
	private void Awake()
	{
		_gameInput = new GameInput();
		_weaponHolder = GetComponent<Transform>();

		if (_weapons.Count > 0)
		{
			for (int i = 0; i < _weapons.Count; i++)
			{
				_weapons[i].transform.position = _weaponHolder.position;
				_weapons[i].transform.rotation = _weaponHolder.rotation;
				_weapons[i].OnUnequip();
			}
			_weaponIndex = 0;
			ChangeWeapon(_weaponIndex);
		}
	}

	private void Update()
	{
		if (_currentWeapon != null && _isShooting == true)
		{
			_currentWeapon.TryShoot();
		}
	}

	private void OnEnable()
	{
		_gameInput.CharacterControll.FirstAttack.performed += StartShoot;
		_gameInput.CharacterControll.FirstAttack.canceled += EndShoot;
		_gameInput.CharacterControll.NextWeapon.performed += SwitchToNextWeapon;
		_gameInput.CharacterControll.PreviousWeapon.performed += SwitchToPreviousWeapon;
		_gameInput.CharacterControll.Reload.performed += Reload;
		_gameInput.Enable();
	}

	private void OnDisable()
	{
		_gameInput.CharacterControll.FirstAttack.performed -= StartShoot;
		_gameInput.CharacterControll.FirstAttack.canceled -= EndShoot;
		_gameInput.CharacterControll.NextWeapon.performed -= SwitchToNextWeapon;
		_gameInput.CharacterControll.PreviousWeapon.performed -= SwitchToPreviousWeapon;
		_gameInput.CharacterControll.Reload.performed -= Reload;
		_gameInput.Disable();
	}

	private void StartShoot(InputAction.CallbackContext context)
	{
		_isShooting = true;
	}

	private void EndShoot(InputAction.CallbackContext context)
	{
		_isShooting = false;
	}

	private void Reload(InputAction.CallbackContext context)
	{
		_currentWeapon.Reload();
	}

	private void ChangeWeapon(int index)
	{
		if (index < 0 || index >= _weapons.Count) return;
		if (_currentWeapon == _weapons[index]) return;

		if (_currentWeapon != null)
		{
			_currentWeapon.OnUnequip();
		}

		_weaponIndex = index;
		_currentWeapon = _weapons[index];
		_currentWeapon.OnEquip();
	}

	private void SwitchToNextWeapon(InputAction.CallbackContext context)
	{
		int index = _weaponIndex + 1;
		if (index == _weapons.Count)
		{
			index = 0;
		}
		ChangeWeapon(index);
	}

	private void SwitchToPreviousWeapon(InputAction.CallbackContext context)
	{
		int index = _weaponIndex - 1;
		if (index < 0)
		{
			index = _weapons.Count - 1;
		}
		ChangeWeapon(index);
	}
}
