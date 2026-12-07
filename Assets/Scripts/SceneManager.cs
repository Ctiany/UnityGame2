using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ResetScene : MonoBehaviour
{   public HidingManager hidingManager;
    public UnityEvent resetEntireGame;
    public ScoreManager scoreManager; //reset score on start
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Load the input scene
        hidingManager.state = HidingManager.States.TITLE;
        scoreManager.score = 0;
    }

    // Update is called once per frame
    void test_reset()
    {
        bool rKey = Input.GetKeyUp(KeyCode.R);
        if (rKey)
        {
            hidingManager.state = HidingManager.States.TITLE; //done here
            resetEntireGame?.Invoke();
        }
    }
    void test_pause()
    {
        if (Input.GetKeyUp(KeyCode.P) && hidingManager.state == HidingManager.States.GAMEPLAY) hidingManager.state = HidingManager.States.PAUSE;
        else if (Input.GetKeyUp(KeyCode.P) && hidingManager.state == HidingManager.States.PAUSE) hidingManager.state = HidingManager.States.GAMEPLAY;
    }
    void test_startGame()
    {
        if (hidingManager.state == HidingManager.States.TITLE && Input.GetKeyUp(KeyCode
        .Space)) hidingManager.state = HidingManager.States.GAMEPLAY;
    }
    public void invokeGameOver() //called by unity event
    {
        hidingManager.state = HidingManager.States.GAMESTOP;
    }
    void Update()
    {
        test_reset();
        test_startGame();
        test_pause();
    }
}
