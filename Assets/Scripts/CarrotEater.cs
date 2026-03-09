using UnityEngine;

public class Carrots : MonoBehaviour
{
    [SerializeField] private GameObject carrotPrefab;
    [SerializeField] private BoxCollider groundCollider;
    [SerializeField] private int carrotHunger = 10;

    void Start()
    {

        //Spawns Carrots based on how Hungry we set the horse to (e.g. 10 Hunger = 10 carrots)
        //This means we only need one game object per set of carrots to help optimise the spawning, and also makes sure the game never calls more than we need
        for (int i = 0; i < carrotHunger; i++)
        {
            Vector3 startPos = RandomPointInBounds(groundCollider.bounds);
            Instantiate(carrotPrefab, startPos, Quaternion.identity);
        }
    }

        //Keeps the Carrots inside the bounds theyre set to (marked by the grey fences)
    public static Vector3 RandomPointInBounds(Bounds bounds)
    {
        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            1f,
            Random.Range(bounds.min.z, bounds.max.z)
            );
    }
}