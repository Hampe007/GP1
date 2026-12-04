using UnityEngine;

public class UnphasedAbility : AbilitySuperclass
{
    protected override void ApplyAbilityEffect()
    {
        abilityManagerScript.ActivateUnphasedAbility(affectedPlayer);
    }
}
