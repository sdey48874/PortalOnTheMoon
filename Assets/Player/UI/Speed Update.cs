using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SpeedUpdate : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private TMP_Text healthText;

    Rigidbody rb;
    Health health;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        health = GetComponent<Health>();
    }

    void LateUpdate()
    {
        text.text = "Speed: " + Mathf.Floor(rb.linearVelocity.magnitude).ToString();
        healthText.text = "Health: " + Mathf.Floor(health.playerCurrentHealth).ToString();
    }
}
