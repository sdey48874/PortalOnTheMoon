using UnityEngine;

public class GenericButton : MonoBehaviour
{
    [SerializeField] private CustomEventSystem customEventSystem;

    public Collider entered;
    public bool anythingInThere = false;

    private void OnTriggerEnter(Collider other)
    {
        customEventSystem.Trigger();
        entered = other;
        anythingInThere = true;
    }
    private void OnTriggerExit(Collider other)
    {
        customEventSystem.DeTrigger();
        anythingInThere = false;
    }
}
