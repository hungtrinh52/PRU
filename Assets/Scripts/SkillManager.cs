using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public bool[] unlockedSkills = new bool[3]; // Skill1, Skill2, Skill3

    public void UnlockSkill(int index)
    {
        if (index < unlockedSkills.Length)
        {
            unlockedSkills[index] = true;
            Debug.Log($"Skill {index + 1} đã được mở khóa!");
        }
    }

    public bool IsUnlocked(int index)
    {
        return index < unlockedSkills.Length && unlockedSkills[index];
    }
}
