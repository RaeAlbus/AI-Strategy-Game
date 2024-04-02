using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UnitInterfaceBehaviour : MonoBehaviour
{
    [SerializeField] private GameObject m_prefab;
    [Space(10)]
    [SerializeField] private Transform m_actionTarget;
    [SerializeField] private Transform m_resourceTarget;

    private List<(TextMeshProUGUI action_name, TextMeshProUGUI resource_name)> m_entries;

    private void Awake()
    {
        m_entries = new();
    }

    private void OnEnable()
    {
        m_entries.Clear();
        ClearChildren(m_actionTarget);
        ClearChildren(m_resourceTarget);
    }

    public void InitUnitUI(GridUnit unit)
    {
        var actions = unit.GetUnitActions();

        foreach (var action in actions)
        {
            GameObject a_name = GameObject.Instantiate(m_prefab, m_actionTarget);
            a_name.name = "Action: " + action.action_name;
            GameObject a_resource = GameObject.Instantiate(m_prefab, m_resourceTarget);
            a_resource.name = "Resources for Action: " + action.action_name;

            var entry = (action_name: a_name.GetComponent<TextMeshProUGUI>(), resource_name: a_resource.GetComponent<TextMeshProUGUI>());

            m_entries.Add(entry);

            entry.action_name.text = action.action_name;
            entry.resource_name.text = action.resources.ToString();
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
