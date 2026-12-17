using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [Header("Bars")]

    [Tooltip("The maximum amount of health that Reggie has")] [Range(1, 100)] public float maxHealth;
    [HideInInspector] public float currentHealth;
    public float Oxygen;

    [Header("Combat")]

    [Tooltip("Damage Output of Entity")] public float damage;
    [Tooltip("Defence of Entity")] public float defence;

    [Header("Misc.")]

    [Tooltip("Amount of mula Entity has")] public int currency;
    [Tooltip("if Entity is Alive or not")] public bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;  
    }

    public O2Timer o2Timer;
    public float objectives;
    public float days;
    private void Update()
    {
        Oxygen = gameObject.GetComponent<O2Timer>().timeLeft;
        if (currentHealth <= 0)
        {
            SceneManager.LoadScene("Game Over");
        }

        if (o2Timer.timeLeft <= 0)
        {
            Debug.Log("blublublub");

            SceneManager.LoadScene("Game Over");
        }

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    
}
