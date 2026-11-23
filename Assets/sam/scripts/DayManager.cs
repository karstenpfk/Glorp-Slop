using System.Collections;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    public int dayCusAmount = 3;
    public int currDay = 1;
    public int cusLeftToSpawn;
    public int cusLeft;
    [SerializeField] private GameObject pannel;
    CustomerSpawner CustomerSpawner;
    private Coroutine TSC;
    private bool endDay;
    public int wrongCusToday;

    private void Awake(){
        
        cusLeft = dayCusAmount;
        cusLeftToSpawn = dayCusAmount;
    }

    private void Start(){

        CustomerSpawner = FindAnyObjectByType<CustomerSpawner>();
        TSC = StartCoroutine(TrySpawnigCustomer());
    }

    private void Update(){

        if(endDay == false && cusLeft == 0){

            endDay = true;
            DayEnd();
        }
    }

    IEnumerator TrySpawnigCustomer(){

        yield return new WaitForSeconds(5);
        if (CustomerSpawner.currentCus.Count < 4 && cusLeftToSpawn != 0){

            CustomerSpawner.AddCustomer();
        }
        TSC = StartCoroutine(TrySpawnigCustomer());
    }

    private void DayEnd(){

        if (ToMuchFail() == false)
        {

            StopCoroutine(TSC);
            pannel.SetActive(true);
            //display info
            dayCusAmount++;
            cusLeft = dayCusAmount;
            cusLeftToSpawn = dayCusAmount;
            currDay++;
            endDay = false;
        }
        else if (ToMuchFail() == true) {

            //load fail
            Debug.Log("fail");
            StopCoroutine(TSC);
            pannel.SetActive(true);
        }
    }

    private bool ToMuchFail(){

        int half = Mathf.CeilToInt(dayCusAmount / 2f);
        if (wrongCusToday >= half){

            return true;
        }
        else { 
            
            return false; 
        }
    }


    public void StartNewDay() {

        pannel.SetActive(false);
        TSC = StartCoroutine(TrySpawnigCustomer());
    }
}
