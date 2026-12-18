using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RoleController : MonoBehaviour, IPointerExitHandler
{
    [SerializeField] private Image m_Background;
    [SerializeField] private TextMeshProUGUI m_NameText;
    [SerializeField] private TextMeshProUGUI m_TypeText;
    [SerializeField] private Image m_Icon;
    [SerializeField] private TextMeshProUGUI m_AbilityText;
    [SerializeField] private TextMeshProUGUI m_InfoText;

    // Rôle affiché par une carte posée à la main dans la scène (laissé vide pour les cartes créées par RoleManager)
    [SerializeField] private Role m_Role;

    private void Start()
    {
        // Les cartes créées par RoleManager reçoivent leur rôle via Setup(), elles n'ont pas besoin de ça
        if (m_Role != null)
        {
            Setup(m_Role);
        }
    }

    public void Setup(Role role)
    {
        m_Background.color = role.m_Color;
        m_NameText.text = role.m_RoleName;
        m_TypeText.text = role.m_IsHidden ? "Hidden" : "Public";

        m_Icon.sprite = role.m_Icon;
        m_Icon.enabled = role.m_Icon != null; // Les anciens rôles (A à D) n'ont pas d'icône, donc on cache l'Image plutôt que d'afficher un carré blanc
        m_AbilityText.text = role.m_Ability;
        m_InfoText.text = role.m_Info;
    }

    public void OnPointerExit(PointerEventData data)
    {
        EventSystem.current.SetSelectedGameObject(null);
    }
}
