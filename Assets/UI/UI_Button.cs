using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(EventTrigger))]
public class UI_Button : MonoBehaviour
{
    [SerializeField] float HoverScale;

    private EventTrigger eventTrigger;

    void Start()
    {
        eventTrigger = GetComponent<EventTrigger>();
    }

    public void Hover()
    {

    }
}
