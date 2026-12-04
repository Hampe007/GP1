using UnityEngine;
using System.Collections;

public class AbilityManager : MonoBehaviour
{
    [SerializeField] private Material transparentPlayerMaterial;
    private Material originalPlayerMaterial;

    private Coroutine unphasedRoutine;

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

    public void ActivateUnphasedAbility(GameObject affectedPlayer)
    {
        // Stops any existing UnphasedAbility coroutine before starting a new one
        // This ensures that the ability duration is reset if the player picks up another Unphased ability while one is already active
        if (unphasedRoutine != null)
            StopCoroutine(unphasedRoutine);

        unphasedRoutine = StartCoroutine(UnphasedAbility(affectedPlayer ));
    }

    private IEnumerator UnphasedAbility(GameObject affectedPlayer)
    {
        // Disables collision between player and obstacles in collision matrix
        Physics.IgnoreLayerCollision(playerLayer, obstacleLayer, true);

        Renderer renderer = affectedPlayer.transform.GetComponentInChildren<Renderer>();
        originalPlayerMaterial = renderer.material;
        renderer.material = transparentPlayerMaterial;

        yield return new WaitForSeconds(5f);

        // Re-enables collision between player and obstacles in collision matrix
        Physics.IgnoreLayerCollision(playerLayer, obstacleLayer, false);
        renderer.material = originalPlayerMaterial;
    }
}
