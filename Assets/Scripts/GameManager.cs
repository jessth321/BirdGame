using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject DeathCanvas;


    private void Awake()
    {
        Application.targetFrameRate = 144;

    }

    void Start()
    {

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowDeathCanvas()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        DeathCanvas.SetActive(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene(0);
    }
}
