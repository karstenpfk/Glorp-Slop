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
    DayManager DayManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

        customerSpawner = FindAnyObjectByType<CustomerSpawner>();
        DayManager = FindAnyObjectByType<DayManager>();
        if (DayManager.currDay > 5){

            countDownTime -= 5;
        }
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
        if (newWidth > 0.5f){

            timeImg.color = Color.Lerp(Color.yellow, Color.green, ((newWidth - 0.5f) * 2));
        }
        else if (newWidth < 0.5f){

            timeImg.color = Color.Lerp(Color.red, Color.yellow, (newWidth*2));
        }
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
