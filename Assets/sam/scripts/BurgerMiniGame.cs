using System.Collections.Generic;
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
    [SerializeField] List<ItemData> item;
    Inventory inventory;
    float countDownMaxTime;
    bool forward;
    bool burgerSelected = false;
    bool flip=false;

    [Header("burger select")]
    public int curBurger = 0;
    [SerializeField] List<GameObject> burgerMod;
    [SerializeField] Transform spawnPoint;
    [SerializeField] GameObject burgerSelectorPref;
    [SerializeField] List<RectTransform> selSpawnPoints;
    [SerializeField] GameObject burgerSelect;

    private PlayerMovement playerMovement; // julias edit

    private void Awake ()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
    }
    void Start(){

        inventory = FindAnyObjectByType<Inventory>();
        countDownMaxTime = countDownTime;
    }

    private void OnSelectRight(){

        if (burgerSelected == false){
            
            curBurger++;
            ValueChange();
        }
    }

    private void OnSelectLeft(){

        if (burgerSelected == false){

            curBurger--;
            ValueChange();
        }
    }

    public void ButonPres()
    {
        if (burgerSelected == false)
        {

            burgerSelected = true;
        }
        else
        {
            flip = true;
        }
    }
    // Update is called once per frame

    void Update ()
    {
        if ( burgerSelected )
        {
            if ( countDownTime > 0 && forward == false )
            {
                countDownTime -= Time.deltaTime;
            }
            else if ( countDownTime <= 0 && forward == false )
            {
                forward = true;
            }
            else if ( countDownTime < countDownMaxTime && forward == true )
            {
                countDownTime += Time.deltaTime;
            }
            else if ( countDownTime >= countDownMaxTime && forward == true )
            {
                forward = false;
            }

            float newWidth = (float) countDownTime / countDownMaxTime;
            bouwnse.transform.rotation = Quaternion.Lerp(
                point2.rotation, point1.rotation, newWidth
            );

            if ( playerMovement != null &&
                playerMovement.InteractPressed && flip == true )
            {
                flip = false;
                BurgerFlip( newWidth );
            }
        }

        if ( playerMovement != null && playerMovement.InteractPressed )
        {
            burgerSelected = true;
        }

        if ( Keyboard.current != null &&
            Keyboard.current.leftArrowKey.wasPressedThisFrame )
        {
            OnSelectLeft();
        }

        if ( Keyboard.current != null &&
            Keyboard.current.rightArrowKey.wasPressedThisFrame )
        {
            OnSelectRight();
        }
    }




    public void BurgerFlip(float timePro) { 
    
        if(timePro > 0.55f){

            Debug.Log("te vroeg");
        }
        else if(timePro < 0.55f && timePro > 0.45f){

            burger.transform.rotation = Quaternion.Euler(180, 0, 0);
            inventory.PickUpItem(item[curBurger]);
            
        }
        else if(timePro < 0.45f){

            Debug.Log("te laat");
        }
    }


    private void ValueChange(){

        if (curBurger < 0){

            curBurger = burgerMod.Count-1;
        }

        if (curBurger > burgerMod.Count-1){

            curBurger = 0;
        }

        if (burger != null){

            Destroy(burger);
        }

        if (burgerSelect != null){

            Destroy(burgerSelect);
        }

        burger = Instantiate(burgerMod[curBurger], spawnPoint.position, spawnPoint.rotation, spawnPoint);
        burgerSelect = Instantiate(burgerSelectorPref, selSpawnPoints[curBurger].position, selSpawnPoints[curBurger].rotation, selSpawnPoints[curBurger]);

    }
}
