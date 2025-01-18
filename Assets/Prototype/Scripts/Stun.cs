using UnityEngine;

public class Stun : MonoBehaviour
{
    public float stun;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(stun);
        EnemyMovement enemyMovement = other.GetComponent<EnemyMovement>();

        if (other.gameObject.tag == "Enemy")
        {
            enemyMovement.Stun(stun);
        }
    }
}
