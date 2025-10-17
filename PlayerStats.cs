using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int health = 100;
    public int damageTaken = 0;

    public void AddDamage(int amount)
    {
        damageTaken += amount;
        health = Mathf.Max(0, health - amount);
        Debug.Log($"Daño +{amount}. Total daño: {damageTaken}. Salud: {health}");
    }
}
