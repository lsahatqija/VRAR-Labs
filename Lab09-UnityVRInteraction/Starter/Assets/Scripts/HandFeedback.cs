using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Workshop
{
    public sealed class HandFeedback : MonoBehaviour
    {
        [SerializeField] private NearFarInteractor hand;
        [SerializeField] private GameObject grabPrompt;
        [SerializeField] private GameObject releasePrompt;

        private readonly List<IXRInteractable> targets = new();

        private void LateUpdate()
        {
            // TODO 1: Show Release while this hand holds an object, Grab while
            // it can select a target, and hide both prompts otherwise.
            // Hint: GetValidTargets fills targets. Ask the interaction manager
            // IsSelectPossible about each selectable candidate and account for
            // IsBlockedByInteractionWithinGroup while the teleport ray is active.
        }
    }
}

