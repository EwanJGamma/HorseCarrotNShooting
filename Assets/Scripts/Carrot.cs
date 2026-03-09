using UnityEngine;

public class Carrot : MonoBehaviour

 
{
public GameObject Horse;
    public bool eaten;

    private void Start()
    {
        Horse = GameObject.FindWithTag("Player");
    }
    private void OnTriggerEnter(Collider other)
    {
        PlayerControl ph = other.GetComponent<PlayerControl>();
        if (ph != null)
        {
            ph.increasecarrotHunger();
            Destroy(this.gameObject);
        }

        if (other.gameObject.CompareTag("Player"))
        {
            eaten = true;
        }
    }

    private void Update()
    {
        if (eaten == true)
        {
            Destroy(gameObject);
        }
    }
}
