using UnityEngine;
using UnityEngine.InputSystem;

public class SauceGame : MonoBehaviour
{
    public GameObject Prefab;
    public int RayDistance = 100;
    private Vector3 mousePos;
    public LayerMask layerMask = ~0;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue()); 
            if(Physics.Raycast(ray, out hit, RayDistance, layerMask))
            {
                Debug.Log(hit.point);
                mousePos = hit.point;
                Instantiate(Prefab, mousePos, Quaternion.identity);
            }
        }
    }

}
