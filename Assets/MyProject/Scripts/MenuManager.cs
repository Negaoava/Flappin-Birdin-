using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Button startGame;
    public Button endGame;
    public int changeScene;

    // Start is called before the first frame update
    void Start()
    {
        startGame.onClick.AddListener(ChangeScene);
        endGame.onClick.AddListener(Quit);
    }
    void ChangeScene() 
    {
        SceneManager.LoadScene(changeScene);
    }

    void Quit()
    {
        Application.Quit();
    }
    // Update is called once per frame
    void Update()
    {
        
    }

}
