using UnityEngine;

public class TrainSpriteController : MonoBehaviour
{
    public static TrainSpriteController Instance { get; private set; }

    [Header("Gerbong Bawah SpriteRenderers")]
    [Tooltip("SpriteRenderer untuk Gerbong 1 di scene.")]
    [SerializeField] private SpriteRenderer _gerbong1Renderer;

    [Tooltip("SpriteRenderer untuk Gerbong 2 di scene.")]
    [SerializeField] private SpriteRenderer _gerbong2Renderer;

    [Tooltip("SpriteRenderer untuk Gerbong 3 di scene.")]
    [SerializeField] private SpriteRenderer _gerbong3Renderer;

    [Header("Sprite Gerbong Tidur (Kena Sihir Iblis)")]
    [Tooltip("Sprite Gerbong 1 saat kondisi penumpang tertidur kena sihir iblis.")]
    [SerializeField] private Sprite _spriteGerbong1Tidur;

    [Tooltip("Sprite Gerbong 2 saat kondisi penumpang tertidur kena sihir iblis.")]
    [SerializeField] private Sprite _spriteGerbong2Tidur;

    [Tooltip("Sprite Gerbong 3 saat kondisi penumpang tertidur kena sihir iblis.")]
    [SerializeField] private Sprite _spriteGerbong3Tidur;

    [Header("Gerbong Bagian Atas (Roof) GameObjects")]
    [Tooltip("GameObject SpriteRenderer untuk Gerbong 1 bagian atas di scene.")]
    [SerializeField] private GameObject _gerbong1AtasObject;

    [Tooltip("GameObject SpriteRenderer untuk Gerbong 2 bagian atas di scene.")]
    [SerializeField] private GameObject _gerbong2AtasObject;

    [Tooltip("GameObject SpriteRenderer untuk Gerbong 3 bagian atas di scene.")]
    [SerializeField] private GameObject _gerbong3AtasObject;

    public bool IsOnRoof { get; private set; } = false;

    public SpriteRenderer GetGerbong1AtasRenderer() => _gerbong1AtasObject != null ? _gerbong1AtasObject.GetComponent<SpriteRenderer>() : null;
    public SpriteRenderer GetGerbong2AtasRenderer() => _gerbong2AtasObject != null ? _gerbong2AtasObject.GetComponent<SpriteRenderer>() : null;
    public SpriteRenderer GetGerbong3AtasRenderer() => _gerbong3AtasObject != null ? _gerbong3AtasObject.GetComponent<SpriteRenderer>() : null;

    private Sprite _originalGerbong1Sprite;
    private Sprite _originalGerbong2Sprite;
    private Sprite _originalGerbong3Sprite;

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

        if (_gerbong1Renderer != null) _originalGerbong1Sprite = _gerbong1Renderer.sprite;
        if (_gerbong2Renderer != null) _originalGerbong2Sprite = _gerbong2Renderer.sprite;
        if (_gerbong3Renderer != null) _originalGerbong3Sprite = _gerbong3Renderer.sprite;
    }

    private void Start()
    {
        // Pastikan GameObject gerbong atas selalu nonaktif di awal permainan
        SetRoofObjectsActive(false);
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan GameObject gerbong bagian atas.
    /// </summary>
    public void SetRoofObjectsActive(bool active)
    {
        if (_gerbong1AtasObject != null) _gerbong1AtasObject.SetActive(active);
        if (_gerbong2AtasObject != null) _gerbong2AtasObject.SetActive(active);
        if (_gerbong3AtasObject != null) _gerbong3AtasObject.SetActive(active);
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan GameObject gerbong bawah.
    /// </summary>
    public void SetLowerTrainActive(bool active)
    {
        if (_gerbong1Renderer != null) _gerbong1Renderer.gameObject.SetActive(active);
        if (_gerbong2Renderer != null) _gerbong2Renderer.gameObject.SetActive(active);
        if (_gerbong3Renderer != null) _gerbong3Renderer.gameObject.SetActive(active);
    }

    /// <summary>
    /// Mengubah sprite gerbong 1, 2, dan 3 menjadi sprite dengan kondisi penumpang tertidur kena sihir iblis,
    /// serta mengaktifkan gerbong bawah dan menonaktifkan gerbong atas jika sebelumnya di atap.
    /// </summary>
    public void ApplySleepingSprites()
    {
        IsOnRoof = false;

        // Nonaktifkan gerbong atas dan aktifkan gerbong bawah
        SetRoofObjectsActive(false);
        SetLowerTrainActive(true);

        if (_gerbong1Renderer != null && _spriteGerbong1Tidur != null)
        {
            _gerbong1Renderer.sprite = _spriteGerbong1Tidur;
        }

        if (_gerbong2Renderer != null && _spriteGerbong2Tidur != null)
        {
            _gerbong2Renderer.sprite = _spriteGerbong2Tidur;
        }

        if (_gerbong3Renderer != null && _spriteGerbong3Tidur != null)
        {
            _gerbong3Renderer.sprite = _spriteGerbong3Tidur;
        }
    }

    /// <summary>
    /// Beralih ke tampilan gerbong atas: menonaktifkan gerbong bawah dan mengaktifkan GameObject gerbong atas.
    /// </summary>
    public void ApplyRoofSprites()
    {
        IsOnRoof = true;

        // Nonaktifkan gerbong bawah dan aktifkan gerbong atas
        SetLowerTrainActive(false);
        SetRoofObjectsActive(true);
    }

    /// <summary>
    /// Mengembalikan sprite gerbong 1, 2, dan 3 ke kondisi awal (penumpang bangun/normal),
    /// serta menonaktifkan tampilan atap dan mengaktifkan gerbong bawah.
    /// </summary>
    public void RestoreNormalSprites()
    {
        IsOnRoof = false;
        SetRoofObjectsActive(false);
        SetLowerTrainActive(true);

        if (_gerbong1Renderer != null && _originalGerbong1Sprite != null) _gerbong1Renderer.sprite = _originalGerbong1Sprite;
        if (_gerbong2Renderer != null && _originalGerbong2Sprite != null) _gerbong2Renderer.sprite = _originalGerbong2Sprite;
        if (_gerbong3Renderer != null && _originalGerbong3Sprite != null) _gerbong3Renderer.sprite = _originalGerbong3Sprite;
    }
}
