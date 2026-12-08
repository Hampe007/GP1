using System.Collections;
using UnityEngine;

public class BirdFlock : MonoBehaviour
{
    private float moveSpeed = 30f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Lifetime());
    }

    // Update is called once per frame
    void Update()
    {
        transform.position -= Vector3.right * moveSpeed * Time.deltaTime;
    }

    private IEnumerator Lifetime()
    {
        yield return new WaitForSeconds(10f);
        Destroy(gameObject);
    }
}
