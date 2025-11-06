using UnityEngine;

public class SkillController : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
           
            return;
        }
        if (other.CompareTag("Boss") || other.CompareTag("Minions"))
        {
            
            Debug.Log("Đạn bắn trúng mục tiêu: " + other.tag);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Wall"))
        {
            Debug.Log("Đạn bắn trúng Wall.");
            Destroy(gameObject);
        }
    }
}
