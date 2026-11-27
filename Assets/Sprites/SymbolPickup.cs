using UnityEngine;
using TMPro;

public class SymbolPickup : MonoBehaviour
{
    // Pickup Settings
    public int point_value = 1;
    public bool is_fake = false;
    public int fake_penalty_points = 1;
    public bool clamp_score_at_zero = true;
    public float fake_penalty_knockback = 4f;
    public TMP_Text score_text;
    public GameObject winning_bar;

    private static int collected_count = 0;

    private void Awake()
    {
        collected_count = 0;
    }

    private void Start()
    {
        EnsureScoreUIVisible();
        UpdateScoreUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Make sure the object that entered the trigger is the Player.
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null)
            return;

        //Check if this coin is a fake decoy.
        if (is_fake)
        {
            Debug.Log("Picked up a fake symbol: " + gameObject.name);

            //Reduce score on fake coin pickup.
            collected_count -= fake_penalty_points;
            if (clamp_score_at_zero && collected_count < 0)
            {
                collected_count = 0;
            }
            UpdateScoreUI();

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
        UpdateScoreUI();
        
        //Hide the collected coin.
        gameObject.SetActive(false);   
    }
        
    private void EnsureScoreUIVisible()
    {    
        if (winning_bar != null && !winning_bar.activeSelf)
        {
            winning_bar.SetActive(true);
        }

        if (score_text != null)
        {
            if (!score_text.gameObject.activeSelf)
            {
                score_text.gameObject.SetActive(true);
            }

            if (score_text.transform.parent != null && !score_text.transform.parent.gameObject.activeSelf)
            {
                score_text.transform.parent.gameObject.SetActive(true);
            }
        }
    }

    private void UpdateScoreUI()
    {
        EnsureScoreUIVisible();

        if (score_text != null)
        {
            score_text.text = collected_count.ToString();
        }
    }
}