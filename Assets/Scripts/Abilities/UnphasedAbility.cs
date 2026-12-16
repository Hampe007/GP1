using UnityEngine;
using UnityEngine.InputSystem;

public class UnphasedAbility : AbilitySuperclass
{
    protected override void ApplyAbilityEffect()
    {
        playerUnphasedScript = affectedPlayer.GetComponent<PlayerUnphased>();
        playerUnphasedScript.Activate();

    }
}
