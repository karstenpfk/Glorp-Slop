using UnityEngine;
using UnityEngine.SceneManagement;

public class buttons : MonoBehaviour
{
    [SerializeField] private GameObject pannel;
    [SerializeField] private GameObject creditPannel;
    

    public void StartGame(){

        SceneManager.LoadScene("Playerscene");
    }

    public void QuitGame(){

        Application.Quit();
        Debug.Log("quit");
    }

    public void OpenOpitons(){

        pannel.SetActive(true);
    }

    public void CloseOptions(){

        pannel.SetActive(false);
    }
    public void OpenCredits(){

        creditPannel.SetActive(true);
    }

    public void CloseCredits(){

        creditPannel.SetActive(false);
    }
}
