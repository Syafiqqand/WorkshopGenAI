using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HitboxDamageTrigger : MonoBehaviour
{
    private Collider2D _collider;
    private GameObject _owner;
    private int _damage = 10;
    private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        if (_collider != null)
        {
            _collider.isTrigger = true;
            _collider.enabled = false; // Nonaktifkan default saat idle
        }
    }

    /// <summary>
    /// Menetapkan owner/pemilik hitbox sejak inisialisasi awal.
    /// </summary>
    public void SetOwner(GameObject owner)
    {
        _owner = owner;
    }

    /// <summary>
    /// Mengaktifkan hitbox untuk satu ayunan serangan dengan nilai damage dan owner tertentu.
    /// </summary>
    public void EnableHitbox(int damage, GameObject owner)
    {
        _damage = damage;
        _owner = owner;
        _alreadyHit.Clear();

        if (_collider == null)
        {
            _collider = GetComponent<Collider2D>();
        }

        if (_collider != null)
        {
            _collider.isTrigger = true;
            _collider.enabled = true;
        }
    }

    /// <summary>
    /// Menonaktifkan hitbox setelah durasi serangan selesai.
    /// </summary>
    public void DisableHitbox()
    {
        if (_collider != null)
        {
            _collider.enabled = false;
        }
        _alreadyHit.Clear();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryDealDamage(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        TryDealDamage(collision);
    }

    private void TryDealDamage(Collider2D collision)
    {
        // Cegah self-damage ke hierarchy sendiri atau jika owner belum aktif menyerang
        if (collision.transform.root == transform.root) return;
        if (_owner != null && (collision.gameObject == _owner || collision.transform.IsChildOf(_owner.transform) || collision.transform.root == _owner.transform.root))
        {
            return;
        }

        IDamageable damageable = collision.GetComponentInParent<IDamageable>();
        if (damageable == null)
        {
            damageable = collision.GetComponent<IDamageable>();
        }

        if (damageable != null && !damageable.IsDead && !_alreadyHit.Contains(damageable))
        {
            _alreadyHit.Add(damageable);
            damageable.TakeDamage(_damage);
        }
    }
}
