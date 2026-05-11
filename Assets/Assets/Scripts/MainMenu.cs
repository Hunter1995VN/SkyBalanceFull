using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject roundSelectPanel;

  

    public void Start
        ()
    {
        mainMenuPanel.SetActive(false);
        roundSelectPanel.SetActive(true);
    }

    public void CloseRoundSelect()
    {
        mainMenuPanel.SetActive(true);
        roundSelectPanel.SetActive(false);
    }

    public void PlayRound(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }

    public void PlayRound1(string sceneName)
    {
        SceneManager.LoadScene(1);
    }
    public void PlayRound2(string sceneName)
    {
        SceneManager.LoadScene(2);
    }
    public void PlayRound3(string sceneName)
    {
        SceneManager.LoadScene(3);
    }
    public void Exit()
    {
        Application.Quit();
    }
}
