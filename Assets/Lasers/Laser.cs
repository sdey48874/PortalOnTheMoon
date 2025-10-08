using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Laser : MonoBehaviour
{

    [SerializeField] public float rayCastLimit = 1000;
    [SerializeField] private LayerMask laserTransparent = ~0;
    [SerializeField] public bool laserOn = true;
    [SerializeField] public GameObject original;

    private LineRenderer laserVisual;

    private GameObject portalLaser;
    private bool createdPortalLaser = false;

    private void OnEnable()
    {
        laserVisual = GetComponent<LineRenderer>();
        laserVisual.SetPosition(0, transform.position);
    }

    private void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hitObj, rayCastLimit, laserTransparent))
        {
            Portal hitObj_Portal = hitObj.collider.GetComponent<Portal>();

            if (hitObj_Portal != null && !createdPortalLaser)
            {
                portalLaser = Instantiate(
                                original,
                                Portal.TransformPositionBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, hitObj.point) + Portal.TransformDirectionBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, transform.forward) * 0.01f,
                                Portal.TransformRotationBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, transform.rotation),
                                transform
                                );
                createdPortalLaser = true;
            }
            else if (hitObj_Portal != null && createdPortalLaser)
            {
                portalLaser.transform.SetPositionAndRotation
                    (
                        Portal.TransformPositionBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, hitObj.point) + Portal.TransformDirectionBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, transform.forward) * 0.01f,
                        Portal.TransformRotationBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, transform.rotation)
                    );
            }

            else if (hitObj_Portal == null && createdPortalLaser)
            {
                Destroy(portalLaser);
                createdPortalLaser = false;
            }

                laserVisual.SetPosition(1, hitObj.point);

            LaserRedirecter hitObj_LaserRedirecter = hitObj.collider.GetComponent<LaserRedirecter>();
            LaserReciever hitObj_LaserReciever = hitObj.collider.GetComponent<LaserReciever>();

            if (hitObj_LaserRedirecter != null)
            {
                hitObj_LaserRedirecter.LaserEntered();
            }

            if (hitObj_LaserReciever != null)
            {
                hitObj_LaserReciever.Trigger();
            }
        }
    }
}













//using System.Collections;
//using UnityEngine;

//[RequireComponent(typeof(LineRenderer))]
//public class Laser : MonoBehaviour
//{

//    [SerializeField] public float rayCastLimit = 1000;
//    [SerializeField] private LayerMask laserTransparent = ~0;
//    [SerializeField] public bool laserOn = true;
//    [SerializeField] public float clearLaserChildren = 0.05f;
//    [SerializeField] public GameObject original;

//    public LineRenderer laserVisual;

//    private void OnEnable()
//    {
//        laserVisual =  GetComponent<LineRenderer>();
//        laserVisual.SetPosition(0, transform.position);
//        StartCoroutine(nameof(DestroyChildren));
//    }

//    private void Update()
//    {
//        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hitObj, rayCastLimit, laserTransparent))
//        {
//            Portal hitObj_Portal = hitObj.collider.GetComponent<Portal>();

//            if (hitObj_Portal != null)
//            {
//                Instantiate(
//                    original,
//                    Portal.TransformPositionBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, hitObj.point) + Portal.TransformDirectionBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, transform.forward) * 0.01f,
//                    Portal.TransformRotationBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, transform.rotation),
//                    transform
//                    );
//            }

//            laserVisual.SetPosition(1, hitObj.point);

//            LaserRedirecter hitObj_LaserRedirecter = hitObj.collider.GetComponent<LaserRedirecter>();
//            LaserReciever hitObj_LaserReciever = hitObj.collider.GetComponent<LaserReciever>();

//            if (hitObj_LaserRedirecter != null)
//            {
//                hitObj_LaserRedirecter.LaserEntered();
//            }

//            if (hitObj_LaserReciever != null)
//            {
//                hitObj_LaserReciever.Trigger();
//            }
//        }
//    }

//    public IEnumerator DestroyChildren()
//    {
//        while (true)
//        {
//            foreach (Transform child in transform)
//            {
//                Destroy(child.gameObject);
//            }
//            yield return new WaitForSeconds(clearLaserChildren);
//        }
//    }
//}




//using System.Collections.Generic;
//using UnityEngine;

//[RequireComponent(typeof(LineRenderer))]
//public class Laser : MonoBehaviour
//{

//    [SerializeField] public float rayCastLimit = 1000;
//    [SerializeField] public int maxRecursions = 5;
//    [SerializeField] private LayerMask laserTransparent;
//    [SerializeField] public bool laserOn = true;

//    public LineRenderer laserVisual;
//    //private List<Vector3> positions;

//    private Vector3[] positions;
//    private Vector3[] directions;

//    private Vector3 RCPosition;
//    private Vector3 RCDirection;

//    private void Start()
//    {
//        laserVisual = GetComponent<LineRenderer>();

//        laserVisual.positionCount = maxRecursions;
//        //laserVisual.SetPosition(0, transform.position);

//        positions = new Vector3[maxRecursions];
//        directions = new Vector3[maxRecursions];

//        for (int i = 0; i < maxRecursions; i++)
//        {
//            positions[i] = Vector3.zero;
//            directions[i] = Vector3.zero;
//        }

//        positions[0] = transform.position;
//    }

//    private void FixedUpdate()
//    {
//        RCPosition = transform.position; RCDirection = transform.forward;

//        for (int i = 1; i < maxRecursions; i++)
//        {
//            if (Physics.Raycast(RCPosition, RCDirection, out RaycastHit hitObj, rayCastLimit, laserTransparent))
//            //if (Portal.RaycastRecursive(transform.position, transform.forward, laserTransparent, 10, out var hitObj))
//            {
//                //laserVisual.SetPosition(1, hitObj.point);
//                positions[i] = hitObj.point;
//                LaserRedirecter hitObj_LaserRedirecter = hitObj.collider.GetComponent<LaserRedirecter>();
//                LaserReciever hitObj_LaserReciever = hitObj.collider.GetComponent<LaserReciever>();
//                Portal hitObj_Portal = hitObj.collider.GetComponent<Portal>();

//                if (hitObj_LaserRedirecter != null)
//                {
//                    hitObj_LaserRedirecter.LaserEntered();
//                }

//                if (hitObj_LaserReciever != null)
//                {
//                    hitObj_LaserReciever.Trigger();
//                }

//                if (hitObj_Portal == null)
//                {
//                    break;
//                }
//                else
//                {
//                    RCPosition = Portal.TransformPositionBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, hitObj.point);
//                    RCPosition = Portal.TransformDirectionBetweenPortals(hitObj_Portal, hitObj_Portal.targetPortal, RCDirection);
//                }
//            }
//        }

//        laserVisual.SetPositions(positions);
//    }
//}
