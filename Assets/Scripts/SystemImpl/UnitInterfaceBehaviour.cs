using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnitInterfaceBehaviour : MonoBehaviour
{
    [SerializeField] private GameObject m_prefab;
    [Space(10)]
    [SerializeField] private Transform m_actionTarget;
    [SerializeField] private Transform m_resourceTarget;

    private GridUnit m_currentUnit;
    private GridUnit.ActionEntry m_choice;
    private GridUnit.ActionEntry[] m_choices;
    private int m_choiceIndex;
    

    private List<(string name, TextMeshProUGUI action_name, TextMeshProUGUI resource_name)> m_entries;

    private void Awake()
    {
        m_entries = new();
    }

    private void OnEnable()
    {
        m_choice = new GridUnit.ActionEntry(-1, string.Empty, null);
        m_choiceIndex = 0;

        m_entries.Clear();
        ClearChildren(m_actionTarget);
        ClearChildren(m_resourceTarget);
    }

    private void OnDisable()
    {
        gameObject.SetActive(false);
    }

    public void InitUnitUI(GridUnit unit)
    {
        m_currentUnit = unit;
        m_choices = unit.GetUnitActions();
        gameObject.SetActive(true);

        foreach (var action in m_choices)
        {
            GameObject a_name = GameObject.Instantiate(m_prefab, m_actionTarget);
            a_name.name = "Action: " + action.Name;
            GameObject a_resource = GameObject.Instantiate(m_prefab, m_resourceTarget);
            a_resource.name = "Resources for Action: " + action.ResourcesLeft;

            var entry = (name: action.Name, action_name: a_name.GetComponent<TextMeshProUGUI>(), resource_name: a_resource.GetComponent<TextMeshProUGUI>());

            m_entries.Add(entry);

            entry.action_name.text = action.Name;
            entry.resource_name.text = action.ResourcesLeft.ToString();
        }

        UIUpdate(Vector2.zero);
    }

    public GridUnit.ActionEntry GetAction() => m_choice;

    public void OnUIPanInput(InputAction.CallbackContext context)
    {
        if (enabled && context.performed)
        {
            var vec = context.ReadValue<Vector2>();

            UIUpdate(vec);
        }
    }

    private void UIUpdate(Vector2 vec)
    {
        if (vec.y != 0)
        {
            m_entries[m_choiceIndex].action_name.fontStyle = FontStyles.Normal;
            m_entries[m_choiceIndex].resource_name.fontStyle = FontStyles.Normal;

            m_entries[m_choiceIndex].action_name.color = Color.black;
            m_entries[m_choiceIndex].resource_name.color = Color.black;

            m_choices[m_choiceIndex].Behavior.TogglePreviewForUnit(m_currentUnit, false);
        }

        m_choiceIndex = Mathf.Clamp(m_choiceIndex - (int)vec.y, 0, m_entries.Count - 1);

        m_entries[m_choiceIndex].action_name.fontStyle = FontStyles.Bold;
        m_entries[m_choiceIndex].resource_name.fontStyle = FontStyles.Bold;

        Color to_color = !m_choices[m_choiceIndex].Behavior.CanTakeAction(m_currentUnit) ? Color.red : Color.black;

        m_entries[m_choiceIndex].action_name.color = to_color;
        m_entries[m_choiceIndex].resource_name.color = to_color;

        m_choices[m_choiceIndex].Behavior.TogglePreviewForUnit(m_currentUnit, true);
    }

    public void OnUISelectInput(InputAction.CallbackContext context)
    {
        if (enabled && context.performed && m_choices[m_choiceIndex].ResourcesLeft > 0 && m_choices[m_choiceIndex].Behavior.CanTakeAction(m_currentUnit))
        {
            m_choice = m_choices[m_choiceIndex];
        }
    }

    private void ClearChildren(Transform parent)
    {
        if (parent.childCount == 0) return;

        for (int i = parent.childCount - 1; i >= 0; --i) 
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }
}
