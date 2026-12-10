using UnityEngine;
using UnityEngine.Rendering;

public class Interactor : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [SerializeField] private GameObject sliceMinigame;
    public bool cuttingboardAccess;
    public bool grillAccess;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Grill"))
        {
            gameManager.grillInteractUI.SetActive(true);
        }
        if (other.gameObject.CompareTag("Cuttingboard"))
        {
            cuttingboardAccess = true;
        }
    }
    private void Update()
    {
        gameManager.cuttingboardInteractUI.SetActive(cuttingboardAccess);
        gameManager.grillInteractUI.SetActive(grillAccess);
    }
    private void OnTriggerExit(Collider other)
    {
        gameManager.grillInteractUI.SetActive(false);
        cuttingboardAccess = false;
    }
    public void EnterSlicingGame()
    {

        gameManager.currentGameState = GameManager.GameState.slicing;

        sliceMinigame.SetActive(true);

    }
    public void ExitSlicingGame()
    {
        gameManager.currentGameState = GameManager.GameState.game;

        sliceMinigame.SetActive(false);

    }

}