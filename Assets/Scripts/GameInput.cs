using System;
using UnityEngine;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    [Header("Settings")]
    [Tooltip("Status apakah input saat ini aktif menerima masukan.")]
    [SerializeField] private bool _isInputActive = true;

    /// <summary>
    /// Event yang dipanggil saat tombol dash (Space) ditekan.
    /// </summary>
    public event Action OnDashTriggered;

    /// <summary>
    /// Event yang dipanggil saat tombol attack (Klik Kiri Mouse) ditekan.
    /// </summary>
    public event Action OnAttackTriggered;

    /// <summary>
    /// Event yang dipanggil saat tombol interaksi (E) ditekan.
    /// </summary>
    public event Action OnInteractTriggered;

    /// <summary>
    /// Nilai input horizontal (-1f untuk kiri/A, 0f untuk diam, 1f untuk kanan/D).
    /// </summary>
    public float MovementX { get; private set; }

    /// <summary>
    /// Status apakah tombol parry (Shift) sedang ditekan/ditahan.
    /// </summary>
    public bool IsParryHeld { get; private set; }

    public bool IsInputActive
    {
        get => _isInputActive;
        set => _isInputActive = value;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (!_isInputActive)
        {
            MovementX = 0f;
            IsParryHeld = false;
            return;
        }

        ReadMovementInput();
        ReadDashInput();
        ReadAttackInput();
        ReadInteractInput();
        ReadParryInput();
    }

    private void ReadMovementInput()
    {
        float x = 0f;

        // Gerak ke kiri dengan tombol A
        if (Input.GetKey(KeyCode.A))
        {
            x -= 1f;
        }

        // Gerak ke kanan dengan tombol D
        if (Input.GetKey(KeyCode.D))
        {
            x += 1f;
        }

        MovementX = x;
    }

    private void ReadDashInput()
    {
        // Dash dengan tombol Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnDashTriggered?.Invoke();
        }
    }

    private void ReadAttackInput()
    {
        // Attack/Slash dengan klik kiri mouse
        if (Input.GetMouseButtonDown(0))
        {
            OnAttackTriggered?.Invoke();
        }
    }

    private void ReadInteractInput()
    {
        // Interaksi dengan tombol E
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnInteractTriggered?.Invoke();
        }
    }

    private void ReadParryInput()
    {
        // Parry dengan menahan tombol LeftShift atau RightShift
        IsParryHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan penerimaan input gameplay (misal: saat pause atau cutscene).
    /// </summary>
    public void SetInputActive(bool active)
    {
        _isInputActive = active;
        if (!active)
        {
            MovementX = 0f;
            IsParryHeld = false;
        }
    }
}
