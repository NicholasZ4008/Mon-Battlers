using UnityEngine;

[CreateAssetMenu(fileName = "Player", menuName = "Scriptable Objects/Player")]
public class Player : ScriptableObject
{   
    [SerializeField]
    private string _name; // let player choose on start screen
    
    public enum Sex
    {
        Boy = 0,
        Girl = 1
    }

    //useful for later when we need to check if(Gender == Gender.Boy)
    //self-documenting
    [SerializeField]
    private Sex _gender; 
    [SerializeField]
    private Monster[] _party;

    //Getters for read-only
    public string Name{get{return _name;}}

    public Sex Gender{get{return _gender;}}

    public Monster[] Party{get{return _party;}}

}
