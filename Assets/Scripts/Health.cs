using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int currentHealth = 1;
    
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
