using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillBoss : MonoBehaviour
{
    private int damageToPlayer;
    public float lifetime = 1f; // Thời gian hiệu ứng tồn tại (nên khớp với thời lượng animation)

    void Start()
    {
        // Tự động hủy đối tượng sau một khoảng thời gian
        Destroy(gameObject, lifetime);
    }

    // Được BossAttack gọi để đặt sát thương
    public void SetDamage(int damage)
    {
        damageToPlayer = damage;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ va chạm với người chơi
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageToPlayer);

                // Vô hiệu hóa Collider để chỉ gây sát thương một lần
                gameObject.GetComponent<Collider2D>().enabled = false;
            }
        }
    }
}
