using UnityEngine;
using UnityEngine.InputSystem;

public class SauceGame : MonoBehaviour
{
    [SerializeField] private float cooldown = 1f;
    [SerializeField] private float dropHeight = 6f;
    private float CanSpawn;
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
        if (Mouse.current.leftButton.isPressed && Time.time >= CanSpawn)
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out hit, RayDistance, layerMask) )
            {
                Vector3 spawnPosition = new Vector3 (hit.point.x, hit.point.y + dropHeight, hit.point.z);
                GameObject obj = Instantiate(Prefab, spawnPosition, Quaternion.identity);

                Rigidbody rb = obj.GetComponent<Rigidbody>();
                rb.useGravity = true;
                rb.linearVelocity = Vector3.zero;

                CanSpawn = Time.time + cooldown;
            }
        }
    }

}
