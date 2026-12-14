using UnityEngine;
using UnityEngine.Rendering;

public class Interactor : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [SerializeField] private GameObject sliceMinigame;
    [SerializeField] private GameObject grillMinigame;
    public bool cuttingboardAccess;
    public bool grillAccess;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Grill"))
        {
            grillAccess = true;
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
        cuttingboardAccess = false;
        grillAccess = false;
    }
    public void EnterSlicingGame()
    {
        gameManager.currentGameState = GameManager.GameState.slicing;
        sliceMinigame.SetActive(true);
    }
    public void EnterGrillGame()
    {
        gameManager.currentGameState = GameManager.GameState.grill;
        grillMinigame.SetActive(true);
    }
    public void ExitMinigame()
    {
        gameManager.currentGameState = GameManager.GameState.game;
        grillMinigame.SetActive(false);
        sliceMinigame.SetActive(false);
    }
}