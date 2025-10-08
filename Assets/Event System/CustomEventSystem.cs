using UnityEngine;
using UnityEngine.Events;

public class CustomEventSystem : MonoBehaviour
{
    [SerializeField] UnityEvent activation;
    [SerializeField] UnityEvent deactivation;

    public void Trigger()
    {
        activation.Invoke();
    }
    public void DeTrigger()
    {
        deactivation.Invoke();
    }
}
