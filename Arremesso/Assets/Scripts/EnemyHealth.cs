using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ThrowableObject throwable =
            collision.gameObject.GetComponent<ThrowableObject>();

        // Verifica se o objeto realmente está sendo arremessado
        if (throwable == null || !throwable.IsThrown)
            return;

        // Aplica o dano
        TakeDamage(throwable.Damage);

        // Interrompe o arremesso após o impacto
        throwable.StopOnImpact();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log(
            "Inimigo atingido! Resistência restante: " +
            currentHealth
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Inimigo derrotado!");

        Destroy(gameObject);
    }
}