using System.Collections.Generic;
using UnityEngine;

public class BookFlip : MonoBehaviour
{
    [SerializeField] private List<GameObject> pages = new List<GameObject>();
    private int currPage;
    [SerializeField] private GameObject forwardButon;
    [SerializeField] private GameObject backButon;

    public void PageUp() {

        currPage++;
        if (currPage == pages.Count - 1) { 
        
            forwardButon.SetActive(false);
        }

        if (currPage >= 0 && backButon.activeInHierarchy == false) {
        
            backButon.SetActive(true);
        }

        PageChange();
    }

    public void PageDown() { 
    
        currPage--;
        if (currPage == 0){

            backButon.SetActive(false);
        }

        if (currPage <= pages.Count && forwardButon.activeInHierarchy == false){

            forwardButon.SetActive(true);
        }

        PageChange();
    }

    private void PageChange() {

        for (int i = 0; i < pages.Count; i++){

            if (i != currPage){

                pages[i].SetActive(false);
            }
            else if (i == currPage){

                pages[i].SetActive(true);
            }
        }
    }

}
