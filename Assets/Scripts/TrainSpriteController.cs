using UnityEngine;

public class TrainSpriteController : MonoBehaviour
{
    public static TrainSpriteController Instance { get; private set; }

    [Header("Gerbong SpriteRenderers")]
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
    }

    /// <summary>
    /// Mengubah sprite gerbong 1, 2, dan 3 menjadi sprite dengan kondisi penumpang tertidur kena sihir iblis.
    /// </summary>
    public void ApplySleepingSprites()
    {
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
}
