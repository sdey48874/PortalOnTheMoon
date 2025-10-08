//using System.Collections.Generic;
//using UnityEngine;

//public class PortalColliderv0 : MonoBehaviour
//{
//    private List<PortalTraveller> trackedTravellers;

//    [SerializeField] GameObject linkedPortal;

//    private void Start()
//    {
//        trackedTravellers = new List<PortalTraveller>();
//    }
//    private void LateUpdate()
//    {
//        for (int i = 0; i < trackedTravellers.Count; i ++)
//        {
//            PortalTraveller traveller = trackedTravellers[i];
//            Transform travellerT = traveller.transform;

//            Vector3 offsetFromPortal = travellerT.position - transform.position;
//            int portalSide = System.Math.Sign(Vector3.Dot(offsetFromPortal, transform.forward));
//            int portalSideOld = System.Math.Sign(Vector3.Dot(traveller.previousOffsetFromPortal, transform.forward));

//            if (portalSide != portalSideOld)
//            {
//                Debug.Log("TELEPORT!!!");
//                var m = linkedPortal.transform.localToWorldMatrix * transform.worldToLocalMatrix * travellerT.localToWorldMatrix;
//                traveller.Teleport(transform, linkedPortal.transform, m.GetColumn(3), m.rotation);

                
//                //traveller.Teleport(transform, linkedPortal.transform, linkedPortal.transform.position, linkedPortal.transform.rotation * traveller.transform.rotation);
//                //traveller.Teleport(transform, linkedPortal.transform, new Vector3 (0, 15, 0), linkedPortal.transform.rotation * traveller.transform.rotation);
//            }

//            traveller.previousOffsetFromPortal = offsetFromPortal;
//        }
//    }
//    void OnTravellerEnterPortal(PortalTraveller traveller)
//    {
//        if (!trackedTravellers.Contains(traveller))
//        {
//            traveller.EnterPortalThreshold();
//            traveller.previousOffsetFromPortal = traveller.transform.position - transform.position;
//            trackedTravellers.Add(traveller);
//        }
//    }
//    void OnTriggerEnter(Collider other)
//    {
//        var traveller = other.GetComponent<PortalTraveller> ();
//        if (traveller)
//        {
//            OnTravellerEnterPortal(traveller);
//        }
//    }

//    void OnTriggerExit(Collider other)
//    {
//        var traveller = other.GetComponent<PortalTraveller>();
//        if (traveller && trackedTravellers.Contains(traveller))
//        {
//            traveller.ExitPortalThreshold();
//            trackedTravellers.Remove(traveller);
//        }
//    }
//}
