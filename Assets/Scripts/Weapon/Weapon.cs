using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
	[SerializeField] protected WeaponData _data;
	protected int _currentAmmo;
	protected int _spareAmmo = 10;

	private float _timeForNextShoot = 0;

	private void Update()
	{
		_timeForNextShoot -= Time.deltaTime;
	}
	protected abstract void Shoot();

	public virtual void TryShoot()
	{
		if (_timeForNextShoot > 0) return;

		if (_currentAmmo > 0)
		{
			_currentAmmo--;
			_timeForNextShoot = 1f / _data.RateOfFire; //–ассчет выстрелов в секунду (секунда /  ол-во выстрелов в секунду)
			Shoot();
		}
		else
			Reload();
	}

	public virtual void Reload()
	{
		if (_currentAmmo == _data.MaxAmmo || _spareAmmo <= 0)
		{
			return;
		}
		
		if (_data.MaxAmmo - _currentAmmo <= _spareAmmo)
		{
			_spareAmmo -= _data.MaxAmmo - _currentAmmo;
			_currentAmmo = _data.MaxAmmo;
		}
		else
		{
			_currentAmmo += _spareAmmo;
			_spareAmmo = 0;
		}
	}

	public void OnEquip()
	{
		gameObject.SetActive(true);
	}

	public void OnUnequip()
	{
		gameObject.SetActive(false);
	}

	public void PickUpAmmo(int count)
	{
		if (count <= 0)
		{
			Debug.LogError(" ол-во патронов не может быть отрицательным или равным нулю");
			return;
		}

		_spareAmmo += count;
	}
}
