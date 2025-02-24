using UnityEngine;
using System.Collections;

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
        StartCoroutine(Respawn());
    }

    private IEnumerator Respawn()
    {
        GameObject player = GameObject.FindWithTag("Player");
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        playerMovement._canMove = false;
        player.layer = LayerMask.NameToLayer("DeadPlayer");

        yield return new WaitForSeconds(playerMovement.GetDeathTime());

        playerMovement._canMove = true;
        player.transform.root.position = PlayerRespawn.transform.position;
        GameManager.Instance.PlayerRespawn();
        player.layer = LayerMask.NameToLayer("Character");
    }
}
