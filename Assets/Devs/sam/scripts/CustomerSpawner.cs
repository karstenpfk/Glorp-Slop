using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public List<GameObject> customer = new List<GameObject>();
    public List<Customer> currentCus = new List<Customer>();
    public List<Transform> transforms = new List<Transform>();
    public List<bool> posCheck = new List<bool>();
    public int customerCount;
    public int compCus;
    [SerializeField] TextMeshProUGUI countText;
    private DayManager dayManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Debug.Log("START");
        dayManager = FindAnyObjectByType<DayManager>();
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
            Debug.Log("ADD CUSTOMER");
            dayManager.cusLeftToSpawn--;
           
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

    public void RemoveCustomer(Customer c){

        if (c.timedOut == false){

            compCus++;
            countText.text = compCus.ToString();
            dayManager.rightCusToday++;
        }
        else if (c.timedOut == true){

            dayManager.wrongCusToday++;
        }

            dayManager.cusLeft--;
            currentCus.Remove(c);
            posCheck[c.cusPosition] = false;
    }
}

