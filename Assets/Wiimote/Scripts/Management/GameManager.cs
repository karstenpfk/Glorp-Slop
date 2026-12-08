using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState { game, slicing, sauce, grill }
    public GameState currentGameState;

    public List<GameObject> burgerIngredients;
    public GameObject grillInteractUI;
    public GameObject cuttingboardInteractUI;

    public GameObject mainCamera;
    public GameObject cuttingboardCamera;
    private void Start ()
    {
        currentGameState = GameState.game;

        grillInteractUI.SetActive( false );
        cuttingboardInteractUI.SetActive( false );
    }
}
