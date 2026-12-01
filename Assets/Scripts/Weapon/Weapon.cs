using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
	[SerializeField] protected WeaponData _data;
	protected int _currentAmmo = 20;
	protected int _spareAmmo;

	public abstract void Shoot();

	public void TryReload()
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
}
