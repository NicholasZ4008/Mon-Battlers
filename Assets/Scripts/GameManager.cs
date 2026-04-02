using UnityEngine;

public class GameManager : MonoBehaviour
{   
    
    private TurnManager m_TurnManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_TurnManager = new TurnManager();
    }
}
