using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [Header("Aura Iblis")]
    [Tooltip("GameObject Aura Iblis yang memiliki komponen Animator. Akan aktif dan memutar animasi saat penumpang tidur.")]
    [SerializeField] private GameObject _auraIblisObject;

    [Header("Enemy Kloningan 1")]
    [Tooltip("Prefab Enemy Kloningan yang akan di-spawn.")]
    [SerializeField] private GameObject _enemyKloningPrefab;

    [Tooltip("Titik / posisi spawn untuk Enemy Kloningan 1.")]
    [SerializeField] private Transform _spawnPosEnemyKloning1;

    private GameObject _spawnedEnemyKloning1;
    private bool _isAuraIblisTriggered = false;

    public GameObject AuraIblisObject => _auraIblisObject;
    public GameObject EnemyKloningPrefab => _enemyKloningPrefab;
    public Transform SpawnPosEnemyKloning1 => _spawnPosEnemyKloning1;
    public bool IsAuraIblisTriggered => _isAuraIblisTriggered;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Pastikan Aura Iblis nonaktif di awal permainan
        if (_auraIblisObject != null)
        {
            _auraIblisObject.SetActive(false);
        }
    }

    private void Update()
    {
        // Pastikan Aura Iblis tersinkronisasi otomatis jika status atap berubah
        if (_isAuraIblisTriggered && _auraIblisObject != null)
        {
            bool shouldBeActive = !IsPlayerOnRoof();
            if (_auraIblisObject.activeSelf != shouldBeActive)
            {
                UpdateAuraIblisVisibility();
            }
        }
    }

    /// <summary>
    /// Mengaktifkan GameObject Aura Iblis dan memutar animasinya saat penumpang sudah tidur semua.
    /// Hanya aktif jika player tidak sedang berada di gerbong atas.
    /// </summary>
    public void ActivateAuraIblis()
    {
        _isAuraIblisTriggered = true;
        UpdateAuraIblisVisibility();
    }

    /// <summary>
    /// Mengatur status visibilitas Aura Iblis dan musuh saat player berpindah antara atap dan dalam gerbong.
    /// </summary>
    public void SetRoofState(bool isOnRoof)
    {
        UpdateAuraIblisVisibility();
    }

    public void UpdateAuraIblisVisibility()
    {
        bool onRoof = IsPlayerOnRoof();
        bool shouldBeActive = _isAuraIblisTriggered && !onRoof;

        if (_auraIblisObject != null)
        {
            bool wasActive = _auraIblisObject.activeSelf;
            _auraIblisObject.SetActive(shouldBeActive);

            if (shouldBeActive && !wasActive)
            {
                Animator anim = _auraIblisObject.GetComponent<Animator>();
                if (anim != null)
                {
                    anim.enabled = true;
                    anim.Rebind();
                    anim.Update(0f);
                }
            }
        }

        // Sembunyikan juga Enemy Kloning yang sudah di-spawn saat player di atap agar tidak terlihat tembus
        if (_spawnedEnemyKloning1 != null)
        {
            _spawnedEnemyKloning1.SetActive(!onRoof);
        }
    }

    private bool IsPlayerOnRoof()
    {
        return (TriggerDoor.Instance != null && TriggerDoor.Instance.IsPlayerOnRoof)
            || (TrainSpriteController.Instance != null && TrainSpriteController.Instance.IsOnRoof);
    }

    /// <summary>
    /// Melakukan instansiasi prefab enemy kloning pada spawn position yang ditentukan.
    /// Mempertahankan rotasi dan scale asli prefab (hanya posisi yang diambil dari spawn pos).
    /// </summary>
    public GameObject SpawnEnemyKloning1()
    {
        if (_enemyKloningPrefab == null)
        {
            return null;
        }

        Vector3 spawnPos = _spawnPosEnemyKloning1 != null 
            ? _spawnPosEnemyKloning1.position 
            : transform.position;

        // Mempertahankan rotasi asli dari prefab
        Quaternion spawnRot = _enemyKloningPrefab.transform.rotation;

        _spawnedEnemyKloning1 = Instantiate(_enemyKloningPrefab, spawnPos, spawnRot);
        if (_spawnedEnemyKloning1 != null)
        {
            // Memastikan scale 100% identik dengan scale asli prefab
            _spawnedEnemyKloning1.transform.localScale = _enemyKloningPrefab.transform.localScale;

            // Pastikan komponen EnemyAnimationController dan EnemyController ada pada instance
            if (_spawnedEnemyKloning1.GetComponent<EnemyAnimationController>() == null)
            {
                _spawnedEnemyKloning1.AddComponent<EnemyAnimationController>();
            }
            if (_spawnedEnemyKloning1.GetComponent<EnemyController>() == null)
            {
                _spawnedEnemyKloning1.AddComponent<EnemyController>();
            }

            // Jika player kebetulan di atap saat di-spawn, sesuaikan visibilitasnya
            _spawnedEnemyKloning1.SetActive(!IsPlayerOnRoof());
        }
        return _spawnedEnemyKloning1;
    }
}
