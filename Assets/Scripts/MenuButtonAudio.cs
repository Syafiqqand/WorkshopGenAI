using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Komponen kecil untuk tombol menu UI (Main Menu & Game Over) agar memainkan SFX Hover dan Click via AudioManager.
/// </summary>
public class MenuButtonAudio : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    private Selectable _selectable;

    private void Awake()
    {
        _selectable = GetComponent<Selectable>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!IsInteractable()) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayHoverSfx();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!IsInteractable()) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClickSfx();
        }
    }

    private bool IsInteractable()
    {
        return _selectable == null || _selectable.IsInteractable();
    }

    /// <summary>
    /// Memastikan tombol UI memiliki komponen MenuButtonAudio.
    /// </summary>
    public static void AttachTo(Button button)
    {
        if (button == null) return;
        if (button.GetComponent<MenuButtonAudio>() == null)
        {
            button.gameObject.AddComponent<MenuButtonAudio>();
        }
    }
}
