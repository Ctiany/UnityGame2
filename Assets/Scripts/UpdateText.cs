using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UpdateText : MonoBehaviour
{
    private TextMeshPro tm;
    private bool freeze;
    private bool hide;
    public HidingManager hidingManager;
    public ScoreManager scoreManager;
    private void update_freeze_hide()
    {
        if (hidingManager.state == HidingManager.States.GAMESTOP || 
            hidingManager.state == HidingManager.States.PAUSE ||
            hidingManager.state == HidingManager.States.TITLE
        ) freeze = true;
        if (hidingManager.state == HidingManager.States.GAMEPLAY) freeze = false;

        if (hidingManager.state == HidingManager.States.TITLE ||
            hidingManager.state == HidingManager.States.PAUSE
        ) hide = true;
        if (hidingManager.state == HidingManager.States.GAMEPLAY ||
            hidingManager.state == HidingManager.States.GAMESTOP
        ) hide = false;
    }
    void Start()
    {
        tm = GetComponent<TextMeshPro>();
    }
    public void Update_Text(System.String text)
    {
        tm.SetText(text);
    }
    // Update is called once per frame
    void Update()
    {
        if (hidingManager.state == HidingManager.States.GAMEPLAY ||
            hidingManager.state == HidingManager.States.PAUSE ||
            hidingManager.state == HidingManager.States.TITLE
        )
        {
            Update_Text(scoreManager.score.ToString());
        }
        if (hidingManager.state == HidingManager.States.GAMESTOP)
        {
            Update_Text("Collided with " + scoreManager.score.ToString());
        }
    }
}
