using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UpdateText : MonoBehaviour
{
    private TextMeshPro tm;
    private bool isHiding;
    public HidingManager hidingManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tm = GetComponent<TextMeshPro>();
    }
    public void Update_Text(System.String text)
    {
        tm.SetText(text);
    }
    public void hide_freeze()
    {
        isHiding = true;
        Update_Text("");
    }
    public void stop_hiding_unfreeze()
    {
        isHiding = false;
        Update_Text("Go To The Red Spot");
    }
    void update_hiding()
    {
        if (hidingManager.state == HidingManager.States.TITLE && !isHiding) hide_freeze();
        if (hidingManager.state == HidingManager.States.PAUSE) hide_freeze();
        else if (hidingManager.state == HidingManager.States.GAMEPLAY && isHiding) stop_hiding_unfreeze();
    }
    // Update is called once per frame
    void Update()
    {
        update_hiding();
    }
    public void reset_all()
    {
        Update_Text("Go To The Red Spot");
    }
}
