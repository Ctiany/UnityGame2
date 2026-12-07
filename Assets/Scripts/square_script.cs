using System;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class square_script : MonoBehaviour
{
    public float move_speed_orig, colorCoolDown;
    private float move_speed;
    private Transform ts;
    private SpriteRenderer sr;
    public UnityEvent onCollideYellow;
    public UnityEvent onCollideRed;
    private int up, down, left, right;
    bool toggleChangeColor;
    private float lastChangeTime = 0.0f;
    private int currentColor = 0;
    private Color[] colors = {new Color(1.0f, 1.0f, 1.0f), new Color(1.0f, 0.0f, 0.0f), new Color(0.0f, 1.0f, 0.0f), new Color(0.0f, 0.0f, 1.0f)};

    private bool isFreezing; //initially everyone is hiding
    public HidingManager hidingManager;

    //update: new mechanisms for final proj: fire your bullet to destroy circles (everything apart from the red one)
    public GameObject produced_obj;
    private bool z;

    private void GetKey()
    {
        up = Convert.ToInt32(Input.GetKey(KeyCode.UpArrow));
        down = Convert.ToInt32(Input.GetKey(KeyCode.DownArrow));
        left = Convert.ToInt32(Input.GetKey(KeyCode.LeftArrow));
        right = Convert.ToInt32(Input.GetKey(KeyCode.RightArrow));
        toggleChangeColor = Input.GetKey(KeyCode.E);
        z = Input.GetKeyDown(KeyCode.Z);
    }
    private void UpdateColor()
    {
        if(Time.time - lastChangeTime > colorCoolDown && toggleChangeColor)
        {
            lastChangeTime = Time.time;
            currentColor += 1;
            if(currentColor > 3) currentColor = 0;
            sr.color = colors[currentColor];
        }
    }
    private void UpdatePosition()
    {
        Vector3 ds = new Vector3((float)(right - left), (float)(up - down), 0.0f) * Time.deltaTime * move_speed;
        Vector3 new_pos = ts.position + ds;
        if (new_pos.x > 1200) new_pos.x = 1200;
        if (new_pos.x < -1200) new_pos.x = -1200;
        if (new_pos.y > 750) new_pos.y = 750;
        if (new_pos.y < -750) new_pos.y = -750;
        ts.position = new_pos;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        move_speed = move_speed_orig;
        ts = GetComponent<Transform> ();
        sr = GetComponent<SpriteRenderer> ();
        ts.position = new Vector3(-1100.0f, -700.0f, 0.0f);
        sr.color = colors[currentColor];
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (hidingManager.state != HidingManager.States.GAMEPLAY)return;
        if (collision.name == "Yellow Circle(Clone)")
        {
            //Collided with yellow circle, lose
            move_speed = 0.0f;
            onCollideYellow?.Invoke();
        }
        else if (collision.name == "Circle")
        {
            //Collided with red circle, win
            move_speed = 0.0f;
            onCollideRed?.Invoke();
        }
    }

    //whether or not to hide or show (with freeze)
    public void hide_freeze()
    {
        isFreezing = true;
        sr.color = new Color(0.0f, 0.0f, 0.0f, 0.0f); //hides it away
    }
    public void just_freeze()
    {
        isFreezing = false;
    }
    public void stop_hiding_unfreeze()
    {
        isFreezing = false;
        sr.color = colors[currentColor];
    }
    void update_hiding()
    {
        if (hidingManager.state == HidingManager.States.TITLE && !isFreezing) hide_freeze();
        if (hidingManager.state == HidingManager.States.PAUSE) hide_freeze();
        if (hidingManager.state == HidingManager.States.GAMESTOP) isFreezing = true; //just freezes
        if (hidingManager.state == HidingManager.States.GAMEPLAY && isFreezing) stop_hiding_unfreeze();
    }
    void produce_obj()
    {
        if (z)
        {
            GameObject produced = Instantiate(produced_obj);
            produced.transform.position = ts.position;
        }        
    }

    // Update is called once per frame
    void Update()
    {
        update_hiding();
        if (isFreezing) return; //freezes
        GetKey();
        UpdatePosition();
        UpdateColor();
        produce_obj();
    }
    public void reset_all()
    {
        isFreezing = false;
        currentColor = 0;
        move_speed = move_speed_orig;
        ts.position = new Vector3(-1100.0f, -700.0f, 0.0f);
        sr.color = colors[currentColor];
    }
}
