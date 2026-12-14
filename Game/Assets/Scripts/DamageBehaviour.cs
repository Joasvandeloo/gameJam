using UnityEngine;
using UnityEngine.SceneManagement;

public class DamageBehaviour : MonoBehaviour
{
    public float health;

    public virtual void TakeDamage()
    {
        health -= 1;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
        if (health <= 0 && gameObject.CompareTag("Turret"))
        {
            //ScoreManager.Instance.AddScore(5);
        }
    }
}
