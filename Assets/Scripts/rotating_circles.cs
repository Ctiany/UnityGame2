using Unity.Mathematics;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class rotating_circles : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float layer_separation_pt;
    public int number_of_layers;
    public int number_per_layer;
    public float speed; //linear or angular, depending on the user setting below
    public int void_layers; //the first [void_layers] layers won't be instantiated.
    public enum Linear_Angular {
        LINEAR,
        ANGULAR,
    };
    public Linear_Angular linear_angular;
    public GameObject center_obj;
    public GameObject yellow_circle_obj;
    private Vector3 center_coordinates; //we dont edit z component
    private bool should_freeze;
    private float offset_angle;
    private float current_time; //keep the same time over a loop to prevent mild increases interfering with angular displacement
    private List<(GameObject, int, int)> yellow_circles; //prefab objects of yellow circles

    private bool isPaused;
    public HidingManager hidingManager;
    private float init_time = 0;
    //<Game Object, Layer Number, In Layer Number>
    public void freeze() //called by unity event
    {
        should_freeze = true;
    } //`freeze` freezes forever while pause is controlled by player
    public void pause()
    {
        isPaused = true;
        //hide all yellow circles
        foreach ((GameObject current_circle, int i, int j) in yellow_circles)
        {
            current_circle.GetComponent<SpriteRenderer>().color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
        }  
    }
    public void unPause()
    {
        isPaused = false;
        foreach ((GameObject current_circle, int i, int j) in yellow_circles){
            current_circle.GetComponent<SpriteRenderer>().color = new Color(1.0f, 1.0f, 0.0f);
        }
    }
    private Vector3 get_single_position(int layer_number, int acw_number_offset)
    {
        //layer_number starts at 1, acw_number_offset starts at 0
        float radius = (float) layer_number * layer_separation_pt;
        float angular_speed = linear_angular == Linear_Angular.ANGULAR ? speed : (speed / radius);
        //angular displacement = angular speed * time
        float angular_disp = current_time * angular_speed;
        //calculate offset
        angular_disp += offset_angle * acw_number_offset;
        float x = radius * math.cos(angular_disp), y = radius * math.sin(angular_disp);
        Vector3 pos = new Vector3(x, y, 0);
        pos += center_coordinates;
        return pos;
    }
    void update_hiding()
    {
        if (hidingManager.state == HidingManager.States.TITLE && !isPaused) pause();
        if (hidingManager.state == HidingManager.States.PAUSE) pause();
        if (hidingManager.state == HidingManager.States.GAMESTOP) should_freeze = true; //just freeze
        if (hidingManager.state == HidingManager.States.GAMEPLAY && isPaused) unPause();
    }
    void update_position()
    {
        foreach ((GameObject current_circle, int i, int j) in yellow_circles)
        {
            current_circle.transform.position = get_single_position(i, j);
        }
    }
    private void populate_yellow_circles()
    {center_coordinates = center_obj.transform.position;
        should_freeze = false;
        offset_angle = 6.283185307f / (float)number_per_layer;
        //fill yellow circles
        yellow_circles = new List<(GameObject, int, int)>();
        for(int i=void_layers + 1; i<=number_of_layers; i++) //layer starts at 1
        {
            for(int j=0; j<number_per_layer; j++) //offset starts at 0
            {
                GameObject current_obj = Instantiate(yellow_circle_obj);
                current_obj.transform.position = get_single_position(i, j);
                yellow_circles.Add((current_obj, i, j));
            }
        }
        
    }
    void Start()
    {
        populate_yellow_circles();
    }

    // Update is called once per frame
    void Update()
    {
        update_hiding();
        if (isPaused)
        {
            init_time += Time.deltaTime;
            return;
        }
        current_time = Time.time - init_time;
        if (!should_freeze)
        {
            update_position();
        }
        else init_time += Time.deltaTime;
        
    }
    public void reset_all()
    {
        isPaused = false;
        foreach ((GameObject a, int b, int c) in yellow_circles)
        {
            Destroy(a);
        }
        yellow_circles.Clear();
        populate_yellow_circles();
        init_time = Time.time;
    }
}
