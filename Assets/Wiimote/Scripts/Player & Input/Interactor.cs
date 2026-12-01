using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    private void OnTriggerEnter ( Collider other )
    {
        if ( other.gameObject.CompareTag( "Grill" ) )
        {
            gameManager.grillInteractUI.SetActive( true );
        }
        if ( other.gameObject.CompareTag( "Cuttingboard" ) )
        {
            gameManager.cuttingboardInteractUI.SetActive( true );
        }
    }
    private void OnTriggerExit ( Collider other )
    {
        gameManager.grillInteractUI.SetActive( false );
        gameManager.cuttingboardInteractUI.SetActive( false );

    }

}