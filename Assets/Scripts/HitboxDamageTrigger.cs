using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HitboxDamageTrigger : MonoBehaviour
{
    private Collider2D _collider;
    private GameObject _owner;
    private int _damage = 10;
    private bool _isDamageActive = false;
    private bool _isHeavyAttack = false;
    private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();

    public bool IsDamageActive => _isDamageActive;
    public bool IsHeavyAttack => _isHeavyAttack;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        DisableHitbox();
    }

    private void Start()
    {
        DisableHitbox();
    }

    private void OnDisable()
    {
        DisableHitbox();
    }

    /// <summary>
    /// Menetapkan owner/pemilik hitbox sejak inisialisasi awal.
    /// </summary>
    public void SetOwner(GameObject owner)
    {
        _owner = owner;
    }

    /// <summary>
    /// Mengaktifkan hitbox untuk satu ayunan serangan dengan nilai damage, owner, dan flag heavy attack tertentu.
    /// </summary>
    public void EnableHitbox(int damage, GameObject owner, bool isHeavyAttack = false)
    {
        _damage = damage;
        _owner = owner;
        _isHeavyAttack = isHeavyAttack;
        _isDamageActive = true;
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
        _isDamageActive = false;
        _isHeavyAttack = false;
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
        // Hanya proses damage jika hitbox sedang dalam kondisi aktif menyerang (aktif saat frame animasi attack)
        if (!_isDamageActive) return;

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

            // Hitung arah knockback horizontal menjauh dari penyerang
            Vector2 knockbackDir = Vector2.right;
            if (_owner != null)
            {
                float deltaX = collision.bounds.center.x - _owner.transform.position.x;
                knockbackDir = new Vector2(deltaX >= 0f ? 1f : -1f, 0f);
            }
            else
            {
                float deltaX = collision.bounds.center.x - transform.position.x;
                knockbackDir = new Vector2(deltaX >= 0f ? 1f : -1f, 0f);
            }

            damageable.TakeDamage(_damage, knockbackDir, _isHeavyAttack);
        }
    }
}
