using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<GameObject> burgerIngredients;
    public GameObject grillInteractUI;
    public GameObject cuttingboardInteractUI;
    private void Start ()
    {
        grillInteractUI.SetActive( false );
        cuttingboardInteractUI.SetActive( false );
    }
}
