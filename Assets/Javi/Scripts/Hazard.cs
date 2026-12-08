using UnityEngine;

public class Hazards : MonoBehaviour
{
    public float damage = 2 ;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerStats stats))
        {
            Debug.Log("yeouch");
            stats.currentHealth -= damage;
        }
    }
}
