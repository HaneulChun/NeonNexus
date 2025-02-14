using UnityEngine;

public class Stun : MonoBehaviour
{
    public float stun = 1f;

    private EnemyMovement enemyMovement;
    private VisionCone visionCone;

    private BoxCollider BoxCollider;

    private void OnTriggerEnter(Collider other)
    {
        EnemyMovement enemyMovement = other.GetComponent<EnemyMovement>();
        VisionCone visionCome = other.GetComponentInChildren<VisionCone>();

        BoxCollider = other.GetComponent<BoxCollider>();

        if (BoxCollider == other && other.gameObject.tag == "Enemy")
        {
            enemyMovement.Stun(stun);
            visionCome.Stun(stun);
        }
    }
}
