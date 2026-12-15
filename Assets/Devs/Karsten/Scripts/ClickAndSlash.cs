using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using EzySlice;
using WiimoteApi;

public class ClickAndSlash : MonoBehaviour
{
    [SerializeField] private Transform trail;
    [SerializeField] private Material SliceMaterial;
    [SerializeField] private LayerMask sliceLayer;
    [SerializeField] private float distanceFromCamera;
    [SerializeField] private int requiredHulls = 6;

    private Camera Cam;
    private TrailRenderer trailRenderer;
    private Vector3 startPos;
    private Vector3 endPos;
    [SerializeField] private List<GameObject> hitObjects = new List<GameObject>();

    private readonly List<GameObject> hullPieces = new List<GameObject>();
    private bool hullGoalReached;
    public GameObject spawnButton;
    private const string UpperName = "Upper_Hull";
    private const string LowerName = "Lower_Hull";


    void Start()
    {
        Cam = Camera.main;
        distanceFromCamera = Vector3.Distance(Cam.transform.position, Vector3.zero);
        trailRenderer = trail.GetComponent<TrailRenderer>();
    }


    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        Debug.DrawRay(ray.origin, ray.direction * 20f, Color.green);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                startPos = hit.point;
                hitObjects.Clear();
                trailRenderer.gameObject.transform.position = startPos;
                trailRenderer.Clear();
                trailRenderer.AddPosition(startPos);


                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Slice"))
                {
                    if (!hitObjects.Contains(hit.collider.gameObject))
                    {
                        hitObjects.Add(hit.collider.gameObject);
                    }
                }
            }
        }
        else if (Mouse.current.leftButton.isPressed)
        {
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                trailRenderer.AddPosition(hit.point);
                endPos = hit.point;
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Slice"))
                {
                    if (!hitObjects.Contains(hit.collider.gameObject))
                    {
                        hitObjects.Add(hit.collider.gameObject);
                    }
                }
            }

        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (hitObjects.Count > 0)
            {
                Slice(startPos, endPos);

            }
        }


    }


    void Slice(Vector3 StartPoint, Vector3 EndPoint)
    {
        if (hitObjects.Count == 0)
        {
            Debug.Log("No Hitobjects found");
            return;
        }




        foreach (GameObject blok in hitObjects)
        {
            Vector3 dir = (EndPoint - StartPoint).normalized;

            Debug.DrawRay(StartPoint, dir, Color.magenta, 5f);

            Vector3 Normal = Vector3.Cross(dir, Cam.transform.forward).normalized;

            if (blok != null)
            {
                GameObject[] Pieces = blok.SliceInstantiate(StartPoint, Normal, SliceMaterial);


                if (Pieces.Length == 0) return;

                foreach (GameObject pieces in Pieces)
                {
                    pieces.layer = blok.layer;
                    pieces.AddComponent<MeshCollider>().convex = true;
                    pieces.AddComponent<Rigidbody>();
                    pieces.GetComponent<Rigidbody>().AddForce(dir * 5f, ForceMode.Impulse);
                    Destroy(blok, 5f);
                }
                Destroy(blok);


            }
        }
      CheckHulls();
    }
    void CheckHulls()
    {
        if (hullGoalReached) return;

        int upper = 0;
        int lower = 0;

        MeshFilter[] filters = FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);
        foreach (MeshFilter mf in filters)
        {
            if (mf.gameObject.name == UpperName) upper++;
            else if (mf.gameObject.name == LowerName) lower++;
        }
        int total = upper + lower;
            
        if (total >= requiredHulls)
        {
            hullGoalReached = true;
            if(spawnButton != null){
                spawnButton.SetActive(true);
            }
        }
    }
}

