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
    [SerializeField] Transform point3;
    [SerializeField] GameObject bouwnse;
    float countDownMaxTime;
    bool forward;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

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
        //if (newWidth > 0.5f){

        //    bouwnse.transform.position = Vector3.Lerp(point3.position, point1.position, ((newWidth - 0.5f) * 2));
        //    bouwnse.transform.rotation = Quaternion.Lerp(point3.rotation, point1.rotation, ((newWidth - 0.5f) * 2));
        //}
        //else if (newWidth < 0.5f){

        //    bouwnse.transform.position = Vector3.Lerp(point2.position, point3.position, (newWidth * 2));
        //    bouwnse.transform.rotation = Quaternion.Lerp(point2.rotation, point3.rotation, (newWidth* 2));

        //}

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
            
        }
        else if(timePro < 0.45f){

            Debug.Log("te laat");
        }
    }
}
