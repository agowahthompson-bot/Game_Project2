using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SymbolPickup : MonoBehaviour
{
    // Pickup Settings
    public int point_value = 1000;
    public bool is_fake = false;
    public int fake_penalty_points = 500;
    public bool clamp_score_at_zero = true;
    public float fake_penalty_knockback = 4f;
    public TMP_Text score_text;
    public GameObject winning_bar;

    // Audio & Win Settings
    public AudioSource sfx_source;
    public AudioClip start_sound;
    public AudioClip good_coin_sound;
    public AudioClip fake_coin_sound;
    public AudioClip win_sound;
    public int win_score_target = 5000;
    public float load_delay = 1.5f;

    private static int collected_count = 0;
    private static bool has_started_audio = false;
    private static bool has_won = false;

    private void Awake()
    {
        if (SceneManager.GetActiveScene().name == "LevelOne")
        {
            collected_count = 0;
        }

        has_started_audio = false;
        has_won = false;
    }

    private void Start()
    {
        EnsureScoreUIVisible();
        UpdateScoreUI();

        // Play the intro/usher sound once when the game starts
        if (!has_started_audio && sfx_source != null && start_sound != null)
        {
            has_started_audio = true;
            sfx_source.PlayOneShot(start_sound);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null)
            return;

        if (is_fake)
        {
            Debug.Log("Picked up a fake symbol: " + gameObject.name);

            if (sfx_source != null && fake_coin_sound != null)
            {
                sfx_source.PlayOneShot(fake_coin_sound);
            }

            collected_count -= fake_penalty_points;
            if (clamp_score_at_zero && collected_count < 0)
            {
                collected_count = 0;
            }
            UpdateScoreUI();

            Rigidbody2D player_rb = other.GetComponent<Rigidbody2D>();
            if (player_rb != null)
            {
                player_rb.linearVelocity = new Vector2(player_rb.linearVelocity.x, -fake_penalty_knockback);
            }

            gameObject.SetActive(false);
            return;
        }

        // Good coin collected
        collected_count += point_value;
        Debug.Log("Collected " + gameObject.name + "! Total: " + collected_count);
        UpdateScoreUI();

        // Play win sound if target score is reached, otherwise play good coin sound
        if (!has_won && collected_count >= win_score_target)
        {
            has_won = true;
            Debug.Log("Win reached, loading LevelTwo...");

            if (sfx_source != null && win_sound != null)
            {
                sfx_source.PlayOneShot(win_sound);
            }

            LevelTransition transition = FindFirstObjectByType<LevelTransition>();
            if (transition != null)
            {
                transition.TriggerLevelTransition();
            }
            else
            {
                StartCoroutine(LoadLevelAfterDelay());
            }
        }
        else if (sfx_source != null && good_coin_sound != null)
        {
            sfx_source.PlayOneShot(good_coin_sound);
        }

        gameObject.SetActive(false);
    }

    private IEnumerator LoadLevelAfterDelay()
    {
        Debug.Log("LoadLevelAfterDelay started. Waiting " + load_delay + "s...");
        yield return new WaitForSecondsRealtime(load_delay);
        Debug.Log("Calling SceneManager.LoadScene(\"LevelTwo\") now.");
        SceneManager.LoadScene("LevelTwo");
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