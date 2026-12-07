using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class YellowCircleScript : MonoBehaviour
{
    public float move_speed;
    public float color_loop_time;
    public HidingManager hidingManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Transform this_transform;
    private SpriteRenderer this_sprite;
    private bool freeze;
    private bool hide;
    private float logicalTime;
    private float logicalDeltaTime;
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
    void update_time()
    {
        if (!freeze)
        {
            logicalDeltaTime = Time.deltaTime;
            logicalTime += logicalDeltaTime;
        }
    }
    void update_color()
    {   //Three-Phase color
        float r, g, b;
        r = 0.5f * math.sin(logicalTime / color_loop_time * math.PI2) + 0.5f;
        g = 0.5f * math.sin(logicalTime / color_loop_time * math.PI2 + math.PI2/3.0f) + 0.5f;
        b = 0.5f * math.sin(logicalTime / color_loop_time * math.PI2 + math.PI2 * 2.0f/3.0f) + 0.5f;
        this_sprite.color = new Color(r, g, b, 1.0f);
    }
    void update_position()
    {
        this_transform.position += move_speed * logicalDeltaTime * new Vector3(math.cos(this_transform.eulerAngles.z), math.sin(this_transform.eulerAngles.z), 0.0f);
    }
    void check_destroy()
    {
        if (this_transform.position.x > 1300 ||
            this_transform.position.x < -1300 ||
            this_transform.position.y > 850 ||
            this_transform.position.y < -850
        ) Destroy(gameObject);
    }
    private void check_reset_destroy()
    {
        // If the scene is reset, then destroy self
        if (hidingManager.state == HidingManager.States.TITLE) Destroy(gameObject);
    }
    void Start()
    {
        this_transform = this.GetComponent<Transform>();
        this_sprite = this.GetComponent<SpriteRenderer>();
    }
    // Update is called once per frame
    void Update()
    {
        update_freeze_hide();
        check_reset_destroy();
        if (freeze)
        {
            if (hide)
            {
                this_sprite.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
            }
        }
        else
        {
            check_destroy();
            update_time();
            update_color();
            update_position();
        }
    }
}
