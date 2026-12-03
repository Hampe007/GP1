using UnityEngine;
using System.Collections;

public class AbilityManager : MonoBehaviour
{
    private int playerLayer;
    private int obstacleLayer;

    private void Awake()
    {
        playerLayer = LayerMask.NameToLayer("Player");
        obstacleLayer = LayerMask.NameToLayer("Obstacle");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Enables collision between player and obstacles in collision matrix
        Physics.IgnoreLayerCollision(playerLayer, obstacleLayer, false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ActivateUnphasedAbility()
    {
        // Stops any existing UnphasedAbility coroutine before starting a new one
        // This ensures that the ability duration is reset if the player picks up another Unphased ability while one is already active
        StopCoroutine(UnphasedAbility());

        StartCoroutine(UnphasedAbility());
    }

    private IEnumerator UnphasedAbility()
    {
        // Disables collision between player and obstacles in collision matrix
        Physics.IgnoreLayerCollision(playerLayer, obstacleLayer, true);

        yield return new WaitForSeconds(5f);

        // Re-enables collision between player and obstacles in collision matrix
        Physics.IgnoreLayerCollision(playerLayer, obstacleLayer, false);
    }
}
