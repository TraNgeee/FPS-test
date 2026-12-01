using UnityEngine;
using System;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
	private float _damage;
	private float _livetime;
	private float _explosionSize;
	private LayerMask _layerMask;

	private bool _isSetup;

	private Rigidbody _rb;

	[SerializeField] private static bool RenderExplosion;

	public event Action<Projectile> OnExploded;

	private void Awake()
	{
		_rb = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (_isSetup)
		{
			_livetime -= Time.deltaTime;
			if (_livetime < 0)
			{
				Explosion();
			}
		}
	}

	private void OnTriggerEnter(Collider collider)
	{
		if (_isSetup)
		{
			Explosion();
		}
	}

	private void Explosion()
	{
		Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionSize, _layerMask);

		foreach (Collider collider in colliders)
		{
			if (collider.TryGetComponent(out IDamageable damagable))
			{
				damagable.TakeDamage(_damage);
			}
		}

		OnExploded?.Invoke(this);
	}

	public void Setup(Vector3 direction, ProjectileWeaponData data)
	{
		_damage = data.Damage;
		_explosionSize = data.ExplosionSize;
		_livetime = data.ProjectileLivetime;
		_layerMask = data.LayerMask;
		_isSetup = true;

		_rb.linearVelocity = direction * data.ProjectileSpeed;
	}

	public void Shutdown()
	{
		_isSetup = false;
		_rb.linearVelocity = Vector3.zero;
	}
}