using UnityEngine;

public class Stun : MonoBehaviour
{
    public float stun = 1f;

    public EnemyMovement enemyMovement;

    private void OnTriggerEnter(Collider other)
    {
        EnemyMovement enemyMovement = other.GetComponent<EnemyMovement>();

        if (other.gameObject.tag == "Enemy")
        {
            enemyMovement.Stun(stun);
        }
    }
}
