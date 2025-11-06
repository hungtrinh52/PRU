using UnityEngine;
using UnityEngine.SceneManagement; // Dùng ?? t?i l?i màn ch?i

public class PlayerHealth : MonoBehaviour
{
    [Header("Tr?ng thái S?c kh?e")]
    public int maxHealth = 100;
    public int currentHealth;

    // Kêu g?i Unity g?i hàm này khi ??i t??ng ???c kích ho?t l?n ??u tiên
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Hàm này ???c Boss g?i ?? gây sát th??ng
    public void TakeDamage(int damageAmount)
    {
        // Tr? máu
        currentHealth -= damageAmount;

        // Kích ho?t animation B? ?ánh (n?u có)
        // Ví d?: animator.SetTrigger("Hit"); 

        // Ki?m tra xem Ng??i ch?i còn s?ng không
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Ng??i ch?i ?ã ch?t!");

        // 1. Kích ho?t Animation Ch?t
        // animator.SetTrigger("Die"); 

        // 2. T?i l?i màn ch?i hi?n t?i (ho?c hi?n th? Game Over)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // Ho?c: Vô hi?u hóa script di chuy?n, collider, v.v.
        // gameObject.SetActive(false);
    }
}