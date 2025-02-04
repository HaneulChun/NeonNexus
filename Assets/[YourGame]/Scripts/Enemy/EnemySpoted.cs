using UnityEngine;

public class EnemySpoted : MonoBehaviour
{
    [SerializeField] // Where the player will spawn
    private Transform PlayerRespawn; 

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("Player"))
    //    {
    //        RespawnPlayer();
    //    }
    //}

    public void RespawnPlayer()
    {
        GameObject player = GameObject.FindWithTag("Player");
        player.transform.root.position = PlayerRespawn.transform.position;
        GameManager.Instance.PlayerRespawn();
    }
}
