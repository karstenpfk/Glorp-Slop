using UnityEngine;
using UnityEngine.UI;

public class Customer : MonoBehaviour
{
    private CustomerSpawner customerSpawner;
    public int cusPosition;

    [SerializeField] Image timeImg;
    [SerializeField] float countDownTime;
    float countDownMaxTime;
    public bool timedOut = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

        customerSpawner = FindAnyObjectByType<CustomerSpawner>();
        countDownMaxTime = countDownTime;
    }

    void Update(){

        if (countDownTime > 0){

            countDownTime -= Time.deltaTime;
        }
        else if (countDownTime <= 0){

            timedOut = true;
            customerSpawner.RemoveCustomer(this);
            Destroy(gameObject);
        }

        float newWidth = (float)countDownTime / countDownMaxTime;
        timeImg.fillAmount = newWidth;
    }

    private void OnMouseUpAsButton(){

        timedOut = false;
        customerSpawner.RemoveCustomer(this);
        Destroy(gameObject);
    }
    
    public void SetPositon(int pos){

        cusPosition = pos;
    }
}
