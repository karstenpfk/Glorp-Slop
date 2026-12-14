using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class StackingStation : MonoBehaviour
{
    public List<string> list1 = new List<string>();
    [SerializeField] private RecipeData recept1;
    [SerializeField] private RecipeData recept2;
    Inventory inventory;
    [SerializeField] private ItemData tempAdd;
    [SerializeField] private List<Transform> displayPoints = new List<Transform>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

        inventory = FindAnyObjectByType<Inventory>();
    }
    
    public void Interact(){

        if (inventory.isHoldingItem == true){

            AddIng(inventory.item);
            inventory.UseItem();
        }
    }

    public void AddIng(ItemData itemData) { 
    
        list1.Add(itemData.itemName);
        Instantiate(itemData.model, displayPoints[list1.Count -1].transform);

        if (CompareLists(list1, recept1.ingredientenLijst) == true){

            Debug.Log("resept 1");
        }
        else if(CompareLists(list1, recept2.ingredientenLijst)){

            Debug.Log("resept 2");
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame){

            Interact();
        }
    }

    //made with this: https://discussions.unity.com/t/how-do-i-compare-two-lists-for-equality-not-caring-about-order-c/181535
    public static bool CompareLists<T>(List<T> aListA, List<T> aListB)
    {
        if (aListA == null || aListB == null || aListA.Count != aListB.Count)
            return false;
        if (aListA.Count == 0)
            return true;

        Dictionary<T, int> lookUp = new Dictionary<T, int>();
        // create index for the first list
        for (int i = 0; i < aListA.Count; i++)
        {
            int count = 0;
            if (!lookUp.TryGetValue(aListA[i], out count))
            {
                lookUp.Add(aListA[i], 1);
                continue;
            }
            lookUp[aListA[i]] = count + 1;
        }
        for (int i = 0; i < aListB.Count; i++)
        {
            int count = 0;
            if (!lookUp.TryGetValue(aListB[i], out count))
            {
                // early exit as the current value in B doesn't exist in the lookUp (and not in ListA)
                return false;
            }
            count--;
            if (count <= 0)
                lookUp.Remove(aListB[i]);
            else
                lookUp[aListB[i]] = count;
        }
        // if there are remaining elements in the lookUp, that means ListA contains elements that do not exist in ListB
        return lookUp.Count == 0;
    }
}
