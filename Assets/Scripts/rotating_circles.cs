using Unity.Mathematics;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class rotating_circles : MonoBehaviour
{
    public int number_per_layer; //number of objects to shoot per layer
    public int move_speed; //speed at which the center moves
    public float shootInterval; //time interval of shooting rings, in seconds
    public GameObject player_obj;
    public GameObject produced_obj;
    public HidingManager hidingManager;
    private Transform this_transform;
    private SpriteRenderer this_sprite;
    private bool freeze;
    private bool hide;
    private float logicalTime;
    private float logicalDeltaTime;
    private float last_shoot; //**logical** time of last shoot
    private float next_shoot; //**logical** time of next shoot
    private float self_angle;
    private List<GameObject> yellow_circles;
    void update_hide_freeze()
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
    private bool should_shoot() //note: **this does not update last_shoot**
    {
        return logicalTime - last_shoot > shootInterval;
    }
    private void update_shoot_time()
    {
        last_shoot = logicalTime;
        next_shoot = logicalTime + shootInterval;
    }
    private void calc_update_color()
    {
        float in_the_bracket = 2 * math.PI * (logicalTime - last_shoot) / (next_shoot - last_shoot) / 2.0f;
        float gb_ness = math.pow(math.cos(in_the_bracket), 6);
        this_sprite.color = new Color(1.0f, gb_ness, gb_ness);
    }
    
    private void update_self_location_angle()
    {
        //For now, let it follow the player
        Vector3 toPlayerDir = Vector3.Normalize(player_obj.transform.position - this_transform.position);
        this_transform.position += move_speed * toPlayerDir * logicalDeltaTime;
        self_angle = self_angle + move_speed / 10.0f;
        this_transform.eulerAngles = new Vector3(0.0f, 0.0f, self_angle);
    }
    private void shoot()
    {   //just shoots
        //destruction mechanism is stored in objects now,
        //not here
        float angular_sep = 2 * math.PI / number_per_layer;
        for (int i=0; i<number_per_layer; i++)
        {
            GameObject current_obj = Instantiate(produced_obj);
            current_obj.transform.position = this_transform.position;
            current_obj.transform.eulerAngles = new Vector3(0.0f, 0.0f, self_angle + angular_sep * i);
            yellow_circles.Add(current_obj);
        }
    }
    void Start()
    {
        this.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
        yellow_circles = new List<GameObject>();
        this_transform = this.GetComponent<Transform>();
        this_sprite = this.GetComponent<SpriteRenderer>();
        logicalTime = 0.0f;
        update_hide_freeze();
        last_shoot = -shootInterval / 2.0f; //for lighting
    }
    void Update()
    {
        update_hide_freeze();
        if (freeze)
        {
            if (hide)
            {
                this_sprite.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
            }
        }
        else
        {
            update_time();
            calc_update_color();
            update_self_location_angle();
            if (should_shoot())
            {
                update_shoot_time();
                shoot();
            }
        }
    }

}
