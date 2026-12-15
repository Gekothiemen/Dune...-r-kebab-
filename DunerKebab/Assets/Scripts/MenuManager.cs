using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        // Load the main game scene
        int getNextScene = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(getNextScene);
    }
    public void OnQuit()
    {
        Application.Quit();
    }
}
