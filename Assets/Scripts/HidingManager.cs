using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu]
public class HidingManager : ScriptableObject
{
    public enum States
    {
        TITLE,
        GAMEPLAY,
        PAUSE,
        GAMESTOP
    };
    public States state = States.TITLE;
}
