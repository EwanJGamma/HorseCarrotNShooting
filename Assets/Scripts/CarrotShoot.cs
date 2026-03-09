using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class CarrotShoot : MonoBehaviour
{
    //Defines the Pool and the Speed we fire the Chunks at
    public ObjectPool<GameObject> carrotPool;
    public float chunkSpeed;
    public GameObject carrotChunkPrefab;

    private void Update()
    {
        //Fires the Chunk
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Spit();
        }
    }

    void Spit()
    {   
        //Finds the Chunk and  tells it to fire from our current position and rotation, and then tells it to move forward at the assigned chunk speed.
        GameObject carrotChunk = carrotPool.Get();
        carrotChunk.transform.position = transform.position;
        carrotChunk.transform.rotation = transform.rotation;

        Rigidbody rb = carrotChunk.GetComponent<Rigidbody>();

        //Only activates when the chunk has a rigidbody, meaning it'll only be present when it spawns in.
        if (rb != null)
        {
            rb.linearVelocity = carrotChunk.transform.forward * chunkSpeed;
        }

    }

    //Deactivates the chunk after 2 seconds, and returns it to the pool so we can use it again!
    IEnumerator DeactiveChunk(GameObject carrotchunk)
    {
        yield return new WaitForSeconds(2f);
        carrotPool.Release(carrotchunk);
    }
}
