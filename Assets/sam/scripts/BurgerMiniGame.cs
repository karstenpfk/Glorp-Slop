using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BurgerMiniGame : MonoBehaviour
{
    [SerializeField] GameObject burger;
    [SerializeField] float countDownTime;
    [SerializeField] Transform point1;
    [SerializeField] Transform point2;
    [SerializeField] GameObject bouwnse;
    [SerializeField] ItemData item;
    Inventory inventory;
    float countDownMaxTime;
    bool forward;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

        inventory = FindAnyObjectByType<Inventory>();
        countDownMaxTime = countDownTime;
    }

    // Update is called once per frame
    void Update(){

        if (countDownTime > 0 && forward == false){

            countDownTime -= Time.deltaTime;
        }
        else if (countDownTime <= 0 && forward == false){

            forward = true;
        }
        else if (countDownTime < countDownMaxTime && forward == true) {

            countDownTime += Time.deltaTime;
        }
        else if (countDownTime >= countDownMaxTime && forward == true){

            forward = false;
        }

        float newWidth = (float)countDownTime / countDownMaxTime;
        bouwnse.transform.rotation = Quaternion.Lerp(point2.rotation, point1.rotation, newWidth);
       
        if (Keyboard.current.aKey.wasPressedThisFrame){

            BurgerFlip(newWidth);
        }
    }

    public void BurgerFlip(float timePro) { 
    
        if(timePro > 0.55f){

            Debug.Log("te vroeg");
        }
        else if(timePro < 0.55f && timePro > 0.45f){

            burger.transform.rotation = Quaternion.Euler(180, 0, 0);
            inventory.PickUpItem(item);
            
        }
        else if(timePro < 0.45f){

            Debug.Log("te laat");
        }
    }
}
