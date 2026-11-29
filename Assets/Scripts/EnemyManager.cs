using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [Header("Aura Iblis")]
    [Tooltip("GameObject Aura Iblis yang memiliki komponen Animator. Akan aktif dan memutar animasi saat penumpang tidur.")]
    [SerializeField] private GameObject _auraIblisObject;

    [Tooltip("GameObject yang berisi beberapa / kumpulan Aura Iblis. Akan aktif ketika player berhasil membunuh salah satu kloningan.")]
    [SerializeField] private GameObject _auraIblisKloningMatiObject;

    [Header("Enemy Kloningan 1 (Dalam Gerbong)")]
    [Tooltip("Prefab Enemy Kloningan yang akan di-spawn.")]
    [SerializeField] private GameObject _enemyKloningPrefab;

    [Tooltip("Titik / posisi spawn untuk Enemy Kloningan 1.")]
    [SerializeField] private Transform _spawnPosEnemyKloning1;

    [Header("Enemy Kloningan 2 (Atap Gerbong)")]
    [Tooltip("Titik / posisi spawn untuk Enemy Kloningan 2 di atas gerbong.")]
    [SerializeField] private Transform _spawnPosEnemyKloning2;

    [Tooltip("Prefab Enemy Kloningan 2. Jika kosong, otomatis memakai Prefab Enemy Kloningan utama.")]
    [SerializeField] private GameObject _enemyKloning2Prefab;

    [Header("Enemy Real (Final Fight)")]
    [Tooltip("Prefab Enemy Real yang akan di-spawn.")]
    [SerializeField] private GameObject _enemyRealPrefab;

    [Tooltip("Titik / posisi spawn untuk Enemy Real.")]
    [SerializeField] private Transform _spawnPosEnemyReal;

    private GameObject _spawnedEnemyKloning1;
    private GameObject _spawnedEnemyKloning2;
    private GameObject _spawnedEnemyReal;
    private bool _isAuraIblisTriggered = false;
    private bool _isEnemyKloning2DialogueFinished = false;
    private bool _isEnemyKloning2Defeated = false;
    private bool _hasAnyKloningDied = false;

    public GameObject AuraIblisObject => _auraIblisObject;
    public GameObject AuraIblisKloningMatiObject => _auraIblisKloningMatiObject;
    public GameObject EnemyKloningPrefab => _enemyKloningPrefab;
    public Transform SpawnPosEnemyKloning1 => _spawnPosEnemyKloning1;
    public Transform SpawnPosEnemyKloning2 => _spawnPosEnemyKloning2;
    public GameObject EnemyRealPrefab => _enemyRealPrefab;
    public Transform SpawnPosEnemyReal => _spawnPosEnemyReal;
    public GameObject SpawnedEnemyKloning1 => _spawnedEnemyKloning1;
    public GameObject SpawnedEnemyKloning2 => _spawnedEnemyKloning2;
    public GameObject SpawnedEnemyReal => _spawnedEnemyReal;
    public bool IsAuraIblisTriggered => _isAuraIblisTriggered;
    public bool IsEnemyKloning2DialogueFinished => _isEnemyKloning2DialogueFinished;
    public bool IsEnemyKloning2Defeated => _isEnemyKloning2Defeated;
    public bool HasAnyKloningDied => _hasAnyKloningDied;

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

        if (_auraIblisKloningMatiObject != null)
        {
            _auraIblisKloningMatiObject.SetActive(false);
        }
    }

    private void Start()
    {
        UpdateEnemyKloningRoofState(IsPlayerOnRoof());
    }

    private void Update()
    {
        bool onRoof = IsPlayerOnRoof();

        // Pastikan Aura Iblis tersinkronisasi otomatis jika status atap berubah
        if (_isAuraIblisTriggered && _auraIblisObject != null)
        {
            bool shouldBeActive = !onRoof && _spawnedEnemyKloning1 == null;
            if (_auraIblisObject.activeSelf != shouldBeActive)
            {
                UpdateAuraIblisVisibility();
            }
        }

        // Pastikan kumpulan Aura Iblis Kloning Mati hanya aktif jika TIDAK di atas atap
        if (_hasAnyKloningDied && _auraIblisKloningMatiObject != null)
        {
            bool shouldAuraKloningBeActive = !onRoof && _spawnedEnemyReal == null;
            if (_auraIblisKloningMatiObject.activeSelf != shouldAuraKloningBeActive)
            {
                UpdateAuraIblisKloningMatiVisibility();
            }
        }

        // Sinkronkan status Enemy Kloning 2 jika player sudah di atap tapi belum ter-spawn
        if (onRoof && _spawnedEnemyKloning2 == null && !_isEnemyKloning2Defeated && _spawnPosEnemyKloning2 != null)
        {
            UpdateEnemyKloningRoofState(true);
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
    /// Menonaktifkan dan menyembunyikan Aura Iblis (misalnya saat Enemy Kloning 1 sudah di-spawn atau dialognya selesai).
    /// </summary>
    public void DeactivateAuraIblis()
    {
        _isAuraIblisTriggered = false;
        if (_auraIblisObject != null)
        {
            _auraIblisObject.SetActive(false);
        }
    }

    /// <summary>
    /// Mengatur status visibilitas Aura Iblis dan musuh saat player berpindah antara atap dan dalam gerbong.
    /// </summary>
    public void SetRoofState(bool isOnRoof)
    {
        UpdateAuraIblisVisibility();
        UpdateAuraIblisKloningMatiVisibility();
        UpdateEnemyKloningRoofState(isOnRoof);
    }

    public void UpdateAuraIblisVisibility()
    {
        bool onRoof = IsPlayerOnRoof();
        bool shouldBeActive = _isAuraIblisTriggered && !onRoof && _spawnedEnemyKloning1 == null;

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

        UpdateEnemyKloningRoofState(onRoof);
    }

    /// <summary>
    /// Memperbarui visibilitas kumpulan Aura Iblis (yang muncul setelah kloningan mati).
    /// Aura ini tidak boleh aktif jika player berada di gerbong atas (atap).
    /// </summary>
    public void UpdateAuraIblisKloningMatiVisibility()
    {
        bool onRoof = IsPlayerOnRoof();
        bool shouldBeActive = _hasAnyKloningDied && _spawnedEnemyReal == null && !onRoof;

        if (_auraIblisKloningMatiObject != null)
        {
            _auraIblisKloningMatiObject.SetActive(shouldBeActive);
        }
    }

    private void UpdateEnemyKloningRoofState(bool onRoof)
    {
        // 1. Enemy Kloning 1 hanya terlihat di dalam gerbong (!onRoof)
        if (_spawnedEnemyKloning1 != null)
        {
            _spawnedEnemyKloning1.SetActive(!onRoof);
        }

        // 2. Enemy Kloning 2 hanya ada ketika player di atas gerbong (onRoof)
        if (onRoof)
        {
            if (_spawnedEnemyKloning2 == null && !_isEnemyKloning2Defeated)
            {
                SpawnEnemyKloning2(enableAI: _isEnemyKloning2DialogueFinished);
            }
            else if (_spawnedEnemyKloning2 != null)
            {
                _spawnedEnemyKloning2.SetActive(true);
            }
        }
        else
        {
            if (_spawnedEnemyKloning2 != null)
            {
                _spawnedEnemyKloning2.SetActive(false);
            }
        }

        // 3. Enemy Real hanya aktif dan terlihat di dalam gerbong (!onRoof)
        if (_spawnedEnemyReal != null)
        {
            _spawnedEnemyReal.SetActive(!onRoof);
        }
    }

    private bool IsPlayerOnRoof()
    {
        return (TriggerDoor.Instance != null && TriggerDoor.Instance.IsPlayerOnRoof)
            || (TrainSpriteController.Instance != null && TrainSpriteController.Instance.IsOnRoof);
    }

    /// <summary>
    /// Melakukan instansiasi prefab enemy kloning 1 pada spawn position yang ditentukan.
    /// </summary>
    public GameObject SpawnEnemyKloning1()
    {
        if (_enemyKloningPrefab == null)
        {
            return null;
        }

        DeactivateAuraIblis();

        Vector3 spawnPos = _spawnPosEnemyKloning1 != null 
            ? _spawnPosEnemyKloning1.position 
            : transform.position;

        Quaternion spawnRot = _enemyKloningPrefab.transform.rotation;

        _spawnedEnemyKloning1 = Instantiate(_enemyKloningPrefab, spawnPos, spawnRot);
        if (_spawnedEnemyKloning1 != null)
        {
            _spawnedEnemyKloning1.transform.localScale = _enemyKloningPrefab.transform.localScale;

            EnsureEnemyComponents(_spawnedEnemyKloning1);

            EnemyController enemyCtrl = _spawnedEnemyKloning1.GetComponent<EnemyController>();
            if (enemyCtrl != null)
            {
                enemyCtrl.OnHealthChanged += (current, max) =>
                {
                    if (current <= 0)
                    {
                        NotifyKloningDied();
                    }
                };
            }

            _spawnedEnemyKloning1.SetActive(!IsPlayerOnRoof());
        }
        return _spawnedEnemyKloning1;
    }

    /// <summary>
    /// Melakukan instansiasi prefab Enemy Kloningan 2 di atap gerbong.
    /// Hanya aktif jika player sedang berada di atas gerbong.
    /// </summary>
    public GameObject SpawnEnemyKloning2(bool enableAI = false)
    {
        if (_spawnPosEnemyKloning2 == null)
        {
            return null;
        }

        GameObject prefab = _enemyKloning2Prefab != null ? _enemyKloning2Prefab : _enemyKloningPrefab;
        if (prefab == null)
        {
            return null;
        }

        Vector3 spawnPos = _spawnPosEnemyKloning2.position;
        Quaternion spawnRot = prefab.transform.rotation;

        _spawnedEnemyKloning2 = Instantiate(prefab, spawnPos, spawnRot);
        if (_spawnedEnemyKloning2 != null)
        {
            _spawnedEnemyKloning2.transform.localScale = prefab.transform.localScale;

            EnsureEnemyComponents(_spawnedEnemyKloning2);

            EnemyController enemyCtrl = _spawnedEnemyKloning2.GetComponent<EnemyController>();
            if (enemyCtrl != null)
            {
                enemyCtrl.SetAIActive(enableAI);

                // Pantau jika Enemy Kloning 2 mati agar tidak ter-spawn ulang
                enemyCtrl.OnHealthChanged += (current, max) =>
                {
                    if (current <= 0)
                    {
                        _isEnemyKloning2Defeated = true;
                        NotifyKloningDied();
                    }
                };
            }

            _spawnedEnemyKloning2.SetActive(IsPlayerOnRoof());
        }

        return _spawnedEnemyKloning2;
    }

    /// <summary>
    /// Mengaktifkan AI Enemy Kloningan 2 saat sesi dialog selesai, memicu terjadinya battle.
    /// </summary>
    public void ActivateEnemyKloning2AI()
    {
        _isEnemyKloning2DialogueFinished = true;

        if (_spawnedEnemyKloning2 == null)
        {
            SpawnEnemyKloning2(enableAI: true);
        }
        else
        {
            EnemyController enemyCtrl = _spawnedEnemyKloning2.GetComponent<EnemyController>();
            if (enemyCtrl != null)
            {
                enemyCtrl.SetAIActive(true);
            }
        }
    }

    /// <summary>
    /// Mencatat bahwa salah satu kloningan enemy telah mati, membuka syarat kemunculan Enemy Real
    /// dan mengaktifkan GameObject kumpulan aura iblis.
    /// </summary>
    public void NotifyKloningDied()
    {
        _hasAnyKloningDied = true;
        ActivateAuraIblisKloningMati();
    }

    /// <summary>
    /// Mengaktifkan GameObject yang berisi kumpulan beberapa Aura Iblis saat kloningan berhasil dikalahkan.
    /// Hanya aktif jika player tidak sedang berada di gerbong atas.
    /// </summary>
    public void ActivateAuraIblisKloningMati()
    {
        _hasAnyKloningDied = true;
        UpdateAuraIblisKloningMatiVisibility();
    }

    /// <summary>
    /// Menonaktifkan GameObject kumpulan Aura Iblis jika diperlukan.
    /// </summary>
    public void DeactivateAuraIblisKloningMati()
    {
        if (_auraIblisKloningMatiObject != null)
        {
            _auraIblisKloningMatiObject.SetActive(false);
        }
    }

    /// <summary>
    /// Melakukan instansiasi prefab Enemy Real pada spawn position yang ditentukan,
    /// dan langsung melancarkan surprise attack ke player jika diinginkan.
    /// </summary>
    public GameObject SpawnEnemyReal(bool surpriseAttack = true, Transform spawnPosOverride = null)
    {
        if (_spawnedEnemyReal != null)
        {
            return _spawnedEnemyReal;
        }

        // Matikan GameObject Aura Iblis ketika Enemy Real sudah muncul / dipanggil
        DeactivateAuraIblisKloningMati();
        DeactivateAuraIblis();

        GameObject prefab = _enemyRealPrefab != null ? _enemyRealPrefab : _enemyKloningPrefab;
        if (prefab == null)
        {
            return null;
        }

        Transform targetSpawn = spawnPosOverride != null ? spawnPosOverride : _spawnPosEnemyReal;
        Vector3 spawnPos = targetSpawn != null ? targetSpawn.position : transform.position;
        Quaternion spawnRot = prefab.transform.rotation;

        _spawnedEnemyReal = Instantiate(prefab, spawnPos, spawnRot);
        if (_spawnedEnemyReal != null)
        {
            _spawnedEnemyReal.transform.localScale = prefab.transform.localScale;

            EnsureEnemyComponents(_spawnedEnemyReal);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBgm(AudioManager.BgmType.FightKurotsuki);
            }

            EnemyController enemyCtrl = _spawnedEnemyReal.GetComponent<EnemyController>();
            if (enemyCtrl != null)
            {
                enemyCtrl.TypeOfEnemy = EnemyType.EnemyReal;
                enemyCtrl.SetAIActive(true);

                if (surpriseAttack)
                {
                    enemyCtrl.ExecuteSurpriseAttack(isAttack2: false, onComplete: () =>
                    {
                        // Setelah iblis melancarkan serangan tiba-tibanya saat baru muncul:
                        // 1. Matikan AI enemy
                        enemyCtrl.SetAIActive(false);

                        // 2. Matikan inputan player dan masuk ke dialog tanpa background
                        if (GameManager.Instance != null)
                        {
                            GameManager.Instance.SetPlayerActive(false);
                            GameManager.Instance.StartEnemyRealBattleDialogue();
                        }
                    });
                }
            }

            _spawnedEnemyReal.SetActive(!IsPlayerOnRoof());
        }

        return _spawnedEnemyReal;
    }

    /// <summary>
    /// Mengaktifkan AI Enemy Real saat sesi dialog konfrontasi selesai, memulai final battle.
    /// </summary>
    public void ActivateEnemyRealAI()
    {
        if (_spawnedEnemyReal != null)
        {
            EnemyController enemyCtrl = _spawnedEnemyReal.GetComponent<EnemyController>();
            if (enemyCtrl != null)
            {
                enemyCtrl.SetAIActive(true);
            }
        }
    }

    private void EnsureEnemyComponents(GameObject enemyObj)
    {
        if (enemyObj.GetComponent<EnemyAnimationController>() == null)
        {
            enemyObj.AddComponent<EnemyAnimationController>();
        }
        if (enemyObj.GetComponent<EnemyController>() == null)
        {
            enemyObj.AddComponent<EnemyController>();
        }
        if (enemyObj.GetComponent<EnemyHealthBar>() == null)
        {
            enemyObj.AddComponent<EnemyHealthBar>();
        }
    }

    /// <summary>
    /// Mereset seluruh instance musuh dan aura iblis saat game memasuki loop baru (Time Loop).
    /// </summary>
    public void ResetEnemies()
    {
        if (_spawnedEnemyKloning1 != null)
        {
            Destroy(_spawnedEnemyKloning1);
            _spawnedEnemyKloning1 = null;
        }
        if (_spawnedEnemyKloning2 != null)
        {
            Destroy(_spawnedEnemyKloning2);
            _spawnedEnemyKloning2 = null;
        }
        if (_spawnedEnemyReal != null)
        {
            Destroy(_spawnedEnemyReal);
            _spawnedEnemyReal = null;
        }

        _isAuraIblisTriggered = false;
        _isEnemyKloning2DialogueFinished = false;
        _isEnemyKloning2Defeated = false;
        _hasAnyKloningDied = false;

        DeactivateAuraIblis();
        DeactivateAuraIblisKloningMati();
    }
}
