using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using EzySlice;

public class ClickAndSlash : MonoBehaviour
{
    [SerializeField] private Transform trail;
    [SerializeField] private Material SliceMaterial;
    [SerializeField] private LayerMask sliceLayer;
    [SerializeField] private float distanceFromCamera;

    private Camera Cam;
    private TrailRenderer trailRenderer;
    private Vector3 startPos;
    private Vector3 endPos;
    [SerializeField] private List<GameObject> hitObjects = new List<GameObject>();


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
                //Debug.DrawLine(startPos, startPos + (Vector3.up * 2f), Color.blue, 1f);
                //GameObject.CreatePrimitive(PrimitiveType.Sphere).transform.position = startPos;

                hitObjects.Clear();
                trailRenderer.gameObject.transform.position = startPos;
                trailRenderer.Clear();
                trailRenderer.AddPosition(startPos);


                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Slice"))
                {
                    if(!hitObjects.Contains(hit.collider.gameObject))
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
            if(hitObjects.Count > 0)
            {
                Slice(startPos, endPos);
                
            }
        }

            //if (Mouse.current.leftButton.wasPressedThisFrame)
            //{
            //    Debug.Log("Start");
            //    startPos = Mouse.current.position.ReadValue();
            //    hitObjects.Clear();
            //    trail.position = ray.GetPoint(1f);
            //    trail.GetComponent<TrailRenderer>().Clear();
            //}
            //else if (Mouse.current.leftButton.isPressed)
            //{
            //    Debug.Log("bezig");
            //    trail.position = ray.GetPoint(1f);
            //    Debug.DrawRay(ray.origin, ray.direction * 20f, Color.red, 1f);

            //    if (Physics.Raycast(ray, out RaycastHit hit))
            //    {
            //        Debug.Log("Hit: " + hit.collider.name);
            //        if (!hitObjects.Contains(hit.collider.gameObject))
            //        {
            //            hitObjects.Add(hit.collider.gameObject);
            //        }
            //    }
            //}
            //else if (Mouse.current.leftButton.wasReleasedThisFrame)
            //{
            //    Debug.Log("klaar");
            //    Slice(Mouse.current.position.ReadValue());
            //}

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
            Vector3 dir  = (EndPoint -StartPoint).normalized;

            Debug.DrawRay(StartPoint, dir, Color.magenta, 5f);

            Vector3 Normal = Vector3.Cross(dir, Cam.transform.forward).normalized;

            if(blok != null)
            {
                GameObject[] Pieces = blok.SliceInstantiate(StartPoint, Normal, SliceMaterial);
           
            
                if (Pieces.Length == 0) return ;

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
    }
}

