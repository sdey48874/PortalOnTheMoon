using Unity.VisualScripting;
using UnityEngine;

public class Trigger : MonoBehaviour
{
    [SerializeField] CustomEventSystem eventSystem;
    [SerializeField] TriggerType triggerType;

    private bool triggered = false;

    enum TriggerType
    {
        triggerOnce,
        triggerMultiple,
        triggerLook
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggerType != TriggerType.triggerLook && !triggered)
        {
            eventSystem.Trigger();

            if (triggerType == TriggerType.triggerOnce)
            {
                triggered = true;
            }    
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (triggerType != TriggerType.triggerLook && triggerType != TriggerType.triggerOnce)
        {
            eventSystem.DeTrigger();
        }
    }
}
