using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData",
    menuName = "Aranthor/Enemy Data")]
public class Example : ScriptableObject
{
    public string displayName = "Goblin";
    public Sprite sprite;
    [Min(1)] public int maxHealth = 30;
    [Min(0)] public int damage = 5;
    [Range(0.5f, 10f)] public float moveSpeed = 2f;
}