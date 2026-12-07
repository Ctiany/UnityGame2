using UnityEngine;
using UnityEngine.UIElements;

public class BulletScript : MonoBehaviour
{
    public float move_speed;
    public HidingManager hidingManager;
    public ScoreManager scoreManager;
    private Transform this_transform;
    private SpriteRenderer this_sprite;
    private float logicalTime;
    private float logicalDeltaTime;
    private bool hide, freeze;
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
    {
        this_sprite.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
    }
    void update_position()
    {
        this_transform.position += new Vector3(0.0f, logicalDeltaTime * move_speed, 0.0f);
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
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Yellow Circle(Clone)"){
            scoreManager.score += scoreManager.single_addition;
            Destroy(collision.gameObject); //destroy
            Destroy(gameObject); //destroy self
        }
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
