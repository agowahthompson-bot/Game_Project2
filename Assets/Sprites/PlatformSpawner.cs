using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    //Spawning
    public GameObject spawn_prefab;
    public Transform[] spawn_points;
    public float spawn_interval = 2f;
    public int max_spawn_count = 10;
    public float spawn_radius = 2f;
    public float spawn_y_offset = 1.5f;
    public float destroy_after = 5f;

    private float spawn_timer = 0f;
    private int current_spawn_count = 0;

    void Update()
    {
        //If there is time on the spawn_timer...
        if (spawn_timer > 0f)
    {
        spawn_timer -= Time.deltaTime; //Subtract delta time from it.
    }
    else //Otherwise.
    {
        //Check if we have reached the max spawn count.
        if (current_spawn_count < max_spawn_count)
        {
            SpawnObject();
            spawn_timer = spawn_interval; //Reset the timer.
        }
    }
}

private void SpawnObject()
{
    //Make sure we have a prefab to spawn.
    if (spawn_prefab == null)
        return;

    //Determine where to spawn the object.
    Vector3 spawn_position = transform.position;

    if (spawn_points != null && spawn_points.Length > 0)
    {
        int random_index = Random.Range(0, spawn_points.Length);
        if (spawn_points[random_index] != null)
        {
            spawn_position = spawn_points[random_index].position;
        }
    }

    //Add a random 2D offset (X and Y) within the spawn radius.
    Vector3 random_offset = new Vector3(
        Random.Range(-spawn_radius, spawn_radius),
        Random.Range(-spawn_radius, spawn_radius) + spawn_y_offset,
        0f
    );

    //Instance a new object at the calculated position.
    GameObject new_object = Instantiate(spawn_prefab, spawn_position + random_offset, Quaternion.identity);
    current_spawn_count++;

    //Destroy the spawned object after a set time if enabled.
    if (destroy_after > 0f)
    {
        StartCoroutine(DestroyAndFreeSlot(new_object, destroy_after));
    }
}

private System.Collections.IEnumerator DestroyAndFreeSlot(GameObject obj, float delay)
{
    yield return new WaitForSeconds(delay);
    if (obj != null)
    {
        Destroy(obj);
    }
    current_spawn_count = Mathf.Max(0, current_spawn_count - 1);
}

private void OnDrawGizmos()
{
    #region Spawn Area
    Gizmos.color = Color.green;
    Vector3 center = transform.position + new Vector3(0f, spawn_y_offset, 0f);
    Gizmos.DrawWireSphere(center, spawn_radius);

    if (spawn_points != null)
    {
        Gizmos.color = Color.cyan;
        for (int i = 0; i < spawn_points.Length; i++)
        {
            if (spawn_points[i] != null)
            {
                Gizmos.DrawWireSphere(spawn_points[i].position + new Vector3(0f, spawn_y_offset, 0f), spawn_radius);
            }
        }
    }
    #endregion
    }
}