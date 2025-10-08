using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PedestalButton : MonoBehaviour
{
    //[SerializeField] bool onTimer = true;
    [SerializeField] float timerSeconds = 0.1f;
    [SerializeField] UnityEvent onTrigger;
    [SerializeField] UnityEvent onDeTrigger;

    public void Trigger()
    {
        onTrigger.Invoke();
        if (onDeTrigger != null)
            StartCoroutine("DeTrigger");
    }

    private IEnumerator DeTrigger()
    {
        yield return new WaitForSeconds(timerSeconds);

        onDeTrigger.Invoke();
    }
}
