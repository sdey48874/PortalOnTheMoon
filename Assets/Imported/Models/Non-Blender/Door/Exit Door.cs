using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(BoxCollider))]
public class ExitDoor : MonoBehaviour
{
    private Animator animator;
    private Collider doorCollider;

    [SerializeField]
    public float openDelay = 0.5f;

    void Start()
    {
        animator = GetComponent<Animator>();
        doorCollider = GetComponent<Collider>();
    }

    public void OpenDoor()
    {
        animator.SetBool("Open Door", true);
        animator.SetTrigger("Update Door");
        StartCoroutine(nameof(changeTriggerEnabledness), false);
    }

    public void CloseDoor()
    {
        animator.SetBool("Open Door", false);
        animator.SetTrigger("Update Door");
        StartCoroutine(nameof(changeTriggerEnabledness), true);
    }

    private IEnumerator changeTriggerEnabledness(bool enabled)
    {
        yield return new WaitForSeconds(openDelay);
        doorCollider.enabled = enabled;
    }
}
