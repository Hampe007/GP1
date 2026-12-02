using UnityEngine;

public class Star : MonoBehaviour
{
    private GameObject starManager;

    private StarManager starManagerScript;

    private void Awake()
    {
        starManager = GameObject.FindGameObjectWithTag("Star Manager");
        starManagerScript = starManager.GetComponent<StarManager>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            starManagerScript.IncrementStarCount();
            Destroy(gameObject);
        }
    }
}
