using JetBrains.Annotations;
using UnityEngine;

public class Instantiator : MonoBehaviour
{
    [SerializeField] Object obj;

    public void Trigger()
    {
        Instantiate(obj, transform.position, transform.rotation);
    }

}
