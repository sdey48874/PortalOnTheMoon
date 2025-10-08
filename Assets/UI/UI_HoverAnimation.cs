using UnityEngine;

public class UI_HoverAnimation : MonoBehaviour
{
    [SerializeField] private float scaleAmount;
    [SerializeField] private float time;

    private Vector3 initialScale;

    private void Start()
    {
        initialScale = transform.localScale;
    }

    public void HoverEnter()
    {
        LeanTween.scale(this.gameObject, transform.localScale * scaleAmount, time).setEase(LeanTweenType.easeInOutSine);
    }

    public void HoverExit()
    {
        LeanTween.scale(this.gameObject, initialScale, time).setEase(LeanTweenType.easeInOutSine);
    }
}
