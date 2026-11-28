using TMPro;
using UnityEngine;

public enum ObjectiveType
{
    None = 0,
    InvestigateTrain = 1,        // 1. "Selidiki keadaan di dalam kereta."
    FindSuspiciousAura = 2,      // 2. "Temukan sumber aura mencurigakan."
    DefeatBlockingDemon = 3,     // 3. "Kalahkan iblis yang menghadangmu."
    FindRealBody = 4,            // 4. "Cari tubuh asli iblis di atap atau gerbong lain."
    DefeatKurotsuki = 5,         // 5. "Kalahkan Kurotsuki."
    AvoidSleepMagic = 6          // 6. "Temukan cara menghindari sihir tidur."
}

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    [Header("UI References")]
    [Tooltip("Komponen TextMeshPro untuk menampilkan teks isi tujuan.")]
    [SerializeField] private TMP_Text _objectiveText;

    [Tooltip("GameObject root panel tujuan (jika kosong, menggunakan gameObject ini).")]
    [SerializeField] private GameObject _panelRoot;

    [Header("Objective Texts")]
    [TextArea(2, 3)]
    [SerializeField] private string _objective1Text = "Selidiki keadaan di dalam kereta.";

    [TextArea(2, 3)]
    [SerializeField] private string _objective2Text = "Temukan sumber aura mencurigakan.";

    [TextArea(2, 3)]
    [SerializeField] private string _objective3Text = "Kalahkan iblis yang menghadangmu.";

    [TextArea(2, 3)]
    [SerializeField] private string _objective4Text = "Cari tubuh asli iblis di atap atau gerbong lain.";

    [TextArea(2, 3)]
    [SerializeField] private string _objective5Text = "Kalahkan Kurotsuki.";

    [TextArea(2, 3)]
    [SerializeField] private string _objective6Text = "Temukan cara menghindari sihir tidur.";

    private ObjectiveType _currentObjective = ObjectiveType.None;

    public ObjectiveType CurrentObjective => _currentObjective;
    public string CurrentObjectiveText => _objectiveText != null ? _objectiveText.text : string.Empty;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        if (_panelRoot == null)
        {
            _panelRoot = gameObject;
        }

        FindTextComponentIfNeeded();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void FindTextComponentIfNeeded()
    {
        if (_objectiveText == null)
        {
            Transform child = transform.Find("Isi Tujuan");
            if (child != null)
            {
                _objectiveText = child.GetComponent<TMP_Text>();
            }

            if (_objectiveText == null)
            {
                _objectiveText = GetComponentInChildren<TMP_Text>(true);
            }
        }
    }

    /// <summary>
    /// Mengubah teks tujuan berdasarkan enum ObjectiveType.
    /// </summary>
    public void SetObjective(ObjectiveType type)
    {
        _currentObjective = type;

        string targetText = GetTextForObjective(type);
        if (!string.IsNullOrEmpty(targetText))
        {
            SetCustomText(targetText);
        }
    }

    /// <summary>
    /// Mengubah teks tujuan berdasarkan nomor langkah (1 s.d. 6).
    /// </summary>
    public void SetObjective(int stepNumber)
    {
        if (stepNumber >= 1 && stepNumber <= 6)
        {
            SetObjective((ObjectiveType)stepNumber);
        }
    }

    /// <summary>
    /// Menetapkan teks tujuan kustom secara langsung.
    /// </summary>
    public void SetCustomText(string text)
    {
        FindTextComponentIfNeeded();

        if (_objectiveText != null)
        {
            _objectiveText.text = text;
        }

        ShowPanel(true);
    }

    /// <summary>
    /// Mengambil string teks sesuai tipe objektif.
    /// </summary>
    public string GetTextForObjective(ObjectiveType type)
    {
        switch (type)
        {
            case ObjectiveType.InvestigateTrain:
                return _objective1Text;
            case ObjectiveType.FindSuspiciousAura:
                return _objective2Text;
            case ObjectiveType.DefeatBlockingDemon:
                return _objective3Text;
            case ObjectiveType.FindRealBody:
                return _objective4Text;
            case ObjectiveType.DefeatKurotsuki:
                return _objective5Text;
            case ObjectiveType.AvoidSleepMagic:
                return _objective6Text;
            default:
                return string.Empty;
        }
    }

    /// <summary>
    /// Menampilkan atau menyembunyikan panel UI tujuan.
    /// </summary>
    public void ShowPanel(bool show = true)
    {
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(show);
        }
        else
        {
            gameObject.SetActive(show);
        }
    }

    /// <summary>
    /// Menyembunyikan panel UI tujuan.
    /// </summary>
    public void HidePanel()
    {
        ShowPanel(false);
    }

    #region Context Menu Testing
    [ContextMenu("Test Objective 1 (Selidiki Kereta)")]
    public void TestObjective1() => SetObjective(ObjectiveType.InvestigateTrain);

    [ContextMenu("Test Objective 2 (Aura Mencurigakan)")]
    public void TestObjective2() => SetObjective(ObjectiveType.FindSuspiciousAura);

    [ContextMenu("Test Objective 3 (Kalahkan Iblis)")]
    public void TestObjective3() => SetObjective(ObjectiveType.DefeatBlockingDemon);

    [ContextMenu("Test Objective 4 (Cari Tubuh Asli)")]
    public void TestObjective4() => SetObjective(ObjectiveType.FindRealBody);

    [ContextMenu("Test Objective 5 (Kalahkan Kurotsuki)")]
    public void TestObjective5() => SetObjective(ObjectiveType.DefeatKurotsuki);

    [ContextMenu("Test Objective 6 (Hindari Sihir Tidur)")]
    public void TestObjective6() => SetObjective(ObjectiveType.AvoidSleepMagic);
    #endregion
}
