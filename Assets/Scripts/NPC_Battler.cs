using UnityEngine;

[CreateAssetMenu(fileName = "NPC_Battler", menuName = "Scriptable Objects/NPC_Battler")]
public class NPC_Battler : ScriptableObject
{
    public string Name;
    public Monster[] Party;
    public bool Defeated;
}
