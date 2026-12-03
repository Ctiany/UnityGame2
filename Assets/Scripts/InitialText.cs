using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InitialText : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public HidingManager hidingManager;
    private TextMeshPro tm;
    private void updateText(System.String text)
    {
        tm.SetText(text);
    }
    void Start()
    {
        tm = GetComponent<TextMeshPro> ();
    }

    // Update is called once per frame
    void Update()
    {
        if (hidingManager.state == HidingManager.States.TITLE) updateText("Press Space to Begin");
        else if (hidingManager.state == HidingManager.States.PAUSE) updateText(" The Game Is Paused ");
        else updateText("");
    }
    //reset is automatically applied
}
