using UnityEngine;

[CreateAssetMenu(fileName = "Move", menuName = "Scriptable Objects/Move")]
public class Move : ScriptableObject
{
    public enum MoveCategory
    {
        Physical,
        Elemental,
        Status
    }
    [SerializeField]
    private string _name;
    [SerializeField]
    private MoveCategory _category;
    [SerializeField]
    private float _baseDamage;

    // getters
    public string Name{get{return _name;}}
    public MoveCategory Category{get{return _category;}}
    
}
