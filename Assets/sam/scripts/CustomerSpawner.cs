using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public List<GameObject> customer = new List<GameObject>();
    public List<GameObject> activeCustomers = new List<GameObject>();
    public List<Customer> currentCus = new List<Customer>();
    public List<Transform> transforms = new List<Transform>();
    public List<bool> posCheck = new List<bool>();
    public int customerCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnMouseUpAsButton()
    {
        Debug.Log("test");
        AddCustomer();
    }

    public void AddCustomer() {

        if (currentCus.Count < 4) {

            CusShuffel();
            int randomCus = Random.Range(0, customer.Count);
            GameObject newCus = Instantiate(customer[randomCus], transforms[0].position, transforms[0].rotation);

            if(currentCus.Count == 0){

                posCheck[0] = true;
            }

            currentCus.Add(newCus.GetComponent<Customer>());
            newCus.GetComponent<Customer>().SetPositon(0);
            
           
        }
    }

    private void CusShuffel() {

        for (int i = 0; i < currentCus.Count; i++){
            //if removed is lower than 3 old 3 moves to 4 so old 4 and old 3  boht 4

            if (currentCus[i].cusPosition != 3){

                if (posCheck[currentCus[i].cusPosition + 1] == false){

                    currentCus[i].transform.position = transforms[currentCus[i].cusPosition + 1].position;
                    posCheck[currentCus[i].cusPosition] = false;
                    posCheck[currentCus[i].cusPosition + 1] = true;
                    currentCus[i].SetPositon(currentCus[i].cusPosition + 1);
                }
            }
        }
    }

    public void RemoveCustomer(Customer c) { 
    
        currentCus.Remove(c);
        posCheck[c.cusPosition] = false;
    }
}
