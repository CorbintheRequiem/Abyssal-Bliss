using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [Header("Bars")]

    [Tooltip("The maximum amount of health that Reggie has")] [Range(1, 100)] public float maxHealth;
    [HideInInspector] public float currentHealth;

    [Tooltip("The maximum amount of oxygen that Reggie has in his tank")] [Range(0, 50)] public float maxOxy;
    [HideInInspector] public float currentOxy;

    [Header("Combat")]

    [Tooltip("Damage Output of Entity")] public float damage;
    [Tooltip("Defence of Entity")] public float defence;

    [Header("Misc.")]

    [Tooltip("Amount of mula Entity has")] public int currency;
    [Tooltip("if Entity is Alive or not")] public bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        currentOxy = maxOxy;  
    }

    private void Update()
    {
        if (currentHealth <= 0)
            SceneManager.LoadScene("Game Over");

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        if (currentOxy > maxOxy)
            currentOxy = maxOxy;
    }

    
}
