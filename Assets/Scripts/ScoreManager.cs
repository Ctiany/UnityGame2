using UnityEngine;

[CreateAssetMenu(fileName = "ScoreManager", menuName = "Scriptable Objects/ScoreManager")]
public class ScoreManager : ScriptableObject
{
    public int score;
    public int single_addition;
    public void reset_score()
    {
        score = 0;
    }
}
