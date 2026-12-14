using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState { game, slicing, sauce, grill }
    public GameState currentGameState;

    public List<GameObject> burgerIngredients;

    public GameObject interactionUI;
    public GameObject grillInteractUI;
    public GameObject cuttingboardInteractUI;

    public GameObject mainCamera;
    public GameObject cuttingboardCamera;
    public GameObject grillCamera;
    private void Start ()
    {
        currentGameState = GameState.game;

        grillInteractUI.SetActive( false );
        cuttingboardInteractUI.SetActive( false );
    }

    private void Update ()
    {
        if ( currentGameState == GameState.slicing )
        {
            cuttingboardCamera.SetActive( true );
            mainCamera.SetActive( false );
            interactionUI.SetActive(false);
        }
        if ( currentGameState == GameState.grill )
        {
            grillCamera.SetActive( true );
            mainCamera.SetActive( false );
            interactionUI.SetActive( false );
        }

        if ( currentGameState == GameState.game )
        {
            mainCamera.SetActive( true );
            cuttingboardCamera.SetActive( false );
            grillCamera.SetActive( false );
            interactionUI.SetActive(true);
        }
    }
}
