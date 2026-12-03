using UnityEngine;

public class RedCircle : MonoBehaviour
{
    private bool isFreezing;
    private SpriteRenderer sp;
    public HidingManager hidingManager;
    void hide_freeze()
    {
        isFreezing = true;
        sp.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    }
    void stop_hiding_unfreeze()
    {
        isFreezing = false;
        sp.color = new Color(1.0f, 0.0f, 0.0f);
    }
    void update_hiding()
    {
        if (hidingManager.state == HidingManager.States.TITLE) hide_freeze();
        if (hidingManager.state == HidingManager.States.PAUSE) hide_freeze();
        if (hidingManager.state == HidingManager.States.GAMESTOP) isFreezing = true; //just freezes
        if (hidingManager.state == HidingManager.States.GAMEPLAY) stop_hiding_unfreeze();   
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sp = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        update_hiding();
    }
}
