using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillPickup : MonoBehaviour
{
    public int skillID; // 0,1,2 tương ứng với các skill

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SkillManager manager = other.GetComponent<SkillManager>();
            if (manager != null)
            {
                manager.UnlockSkill(skillID);
            }
            Destroy(gameObject);
        }
    }
}