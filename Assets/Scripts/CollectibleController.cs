using UnityEngine;

public class CollectibleController : MonoBehaviour
{
    public float xp;
    public int pickupRange;

    private float speed = 40;
    private static GameObject player;
    private static GenericPlayer gPlayer;

    void Start()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            gPlayer = player.GetComponent<GenericPlayer>();
        }
    }

    void Update()
    {
        if (Vector3.Distance(player.transform.position, transform.position) <= pickupRange * gPlayer.GetXpPickupRangeBonus() / 100.0f) {
            transform.Translate(speed * Time.deltaTime * (player.transform.position - transform.position).normalized);
        }
    }
}
