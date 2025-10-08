using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] public float playerInitialHealth;
    [SerializeField] public float playerMaxHealth;

    [Header("Regeneration")]
    [SerializeField] public bool naturalRegeneration = true;
    [SerializeField] public float naturalRegenerationSpeed = 0.5f;
    [SerializeField] public float naturalRegenerationDelay = 2.0f;

    [Header("On Kill")]
    [SerializeField] private UnityEvent onKill;
    public float playerCurrentHealth;

    private bool regenerating = false;
    private bool dead = false;

    void Start()
    {
        playerCurrentHealth = playerInitialHealth;
    }


    void Update()
    {
        if (playerCurrentHealth < 0.0f)
        {
            onKill.Invoke();
            dead = true;
        }

        if (playerCurrentHealth < playerMaxHealth && !regenerating && naturalRegeneration && !dead)
            StartCoroutine("StartNaturalRegeneration");
    }

    public void Damage(float damageAmount)
    {
        playerCurrentHealth -= damageAmount;
    }

    public void Kill()
    {
        playerCurrentHealth = -100.0f;
        onKill.Invoke();
        dead = true;
    }

    public void Regenerate(float regenAmount)
    {
        playerCurrentHealth += regenAmount;
    }

    public void Revive()
    {
        dead = false;
        playerCurrentHealth = playerInitialHealth;
    }

    private IEnumerator StartNaturalRegeneration()
    {
        regenerating = true;
        yield return new WaitForSeconds(naturalRegenerationDelay);
        while (playerCurrentHealth < playerMaxHealth)
        {
            playerCurrentHealth += Time.deltaTime * naturalRegenerationSpeed;
            yield return null;
        }
        regenerating = false;
    }
}
