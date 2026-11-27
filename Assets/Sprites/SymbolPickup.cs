using UnityEngine;

public class SymbolPickup : MonoBehaviour
{
    // Pickup Settings
    public int point_value = 1;
    public bool is_fake = false;
    public float fake_penalty_knockback = 4f;

    private static int collected_count = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Make sure the object that entered the trigger is the Player.
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null)
            return;

        //Check if this coin is a fake decoy.
        if (is_fake)
        {
            Debug.Log("Picked up a fake symbol: " + gameObject.name);

        //Push the player downward slightly as a penalty.
        Rigidbody2D player_rb = other.GetComponent<Rigidbody2D>();
        if (player_rb != null)
        {
            player_rb.linearVelocity = new Vector2(player_rb.linearVelocity.x, -fake_penalty_knockback);
        }

        //Hide the fake coin.
        gameObject.SetActive(false);
        return;
    }

    //Add to the total collected symbol count.
    collected_count += point_value;
    Debug.Log("Collected " + gameObject.name + "! Total: " + collected_count);
    
    //Hide the collected coin.
    gameObject.SetActive(false);       
}
}
