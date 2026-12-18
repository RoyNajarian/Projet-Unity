using TMPro;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Role", menuName = "ScriptableObjects/Role", order = 1)]
public class Role : ScriptableObject
{
    public string m_RoleName = "Default";
    public Color m_Color = Color.magenta;
    public bool m_IsHidden = false;
    public Sprite m_Icon; // Icône de la carte, Sprite est un type de texture 2D utilisé pour les images dans Unity
    [TextArea] public string m_Ability; // Capacité du rôle
    public string m_Info; // Ligne d'infos
}