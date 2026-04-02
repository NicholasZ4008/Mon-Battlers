using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Monster", menuName = "Scriptable Objects/Monster")]
public class Monster : ScriptableObject
{
    public enum Element
    {
        Nature = 0,
        Flame = 1,
        Tide = 2
    }    

    // SerializeField allows inspector changes to private fields
    // All stats for monsters
    [SerializeField]
    private float _health;
    [SerializeField]
    private float _physical_attack;
    [SerializeField]
    private float _physical_defense;
    [SerializeField]    
    private float _elemental_attack;
    [SerializeField]
    private float _elemental_defense;
    [SerializeField]
    private float _cunning; //status offense
    [SerializeField]
    private float _willpower; //status defense
    [SerializeField]
    private float _speed; 
    [SerializeField]
    private float _catch_rate;
    [SerializeField]
    private Element _element;


    // get setters battle scene monster instance
    // getter protects original health value and creates publc read-only values
    public float Health{get{return _health;}}
    public float Physical_Attack{get{return _physical_attack;}}
    public float Physical_Defense{get{return _physical_defense;}}
    public float Elemental_Attack{get{return _elemental_attack;}}
    public float Elemental_Defense{get{return _elemental_defense;}}
    public float Cunning{get{return _cunning;}}
    public float Willpower{get{return _willpower;}}
    public float Speed{get{return _speed;}}
    public float Catch_Rate{get{return _catch_rate;}}
    public Element Type{get{return _element;}}
}
