using UnityEngine;

public class Customer : MonoBehaviour
{
    private CustomerSpawner customerSpawner;
    public int cusPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        customerSpawner = FindAnyObjectByType<CustomerSpawner>();
    }

    private void OnMouseUpAsButton()
    {
        customerSpawner.RemoveCustomer(this);
        Destroy(gameObject);
    }
    
    public void SetPositon(int pos){

        cusPosition = pos;
    }
}
