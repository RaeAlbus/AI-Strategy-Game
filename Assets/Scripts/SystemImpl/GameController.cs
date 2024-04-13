using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    // screw good OoD. I'm designing this Slay-the-Spire style.
    [HideInInspector] public EventQueue EventQueue;
    [HideInInspector] public AreaView AreaView;
    [HideInInspector] public BlackBoardLocal GlobalBlackboard;

    [SerializeField] private APlayer[] m_players;

    private int m_currentPhase = -1;

    private void Awake()
    {
        if (Instance != null && !Instance.Equals(this)) Destroy(this.gameObject);

        Instance = this;

        EventQueue = GetComponent<EventQueue>();
        AreaView = GetComponent<AreaView>();
        //GlobalBlackboard = new BlackBoardLocal(OccupancyMap.Instance);
    }

    private void Start()
    {
        NextPhase();
    }

    public void NextPhase()
    {
        m_currentPhase = (m_currentPhase + 1) % m_players.Length;

        m_players[m_currentPhase].OnTurnStart();
    }

}
