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
            bool holding = hand.hasSelection;
            bool canGrab = false;
            if (!holding && !hand.IsBlockedByInteractionWithinGroup())
            {
                hand.interactionManager.GetValidTargets(hand, targets);
                foreach (var candidate in targets)
                {
                    if (candidate is HandGrabbable item
                        && hand.interactionManager.IsSelectPossible(hand, item))
                    {
                        canGrab = true;
                        break;
                    }
                }
            }

            grabPrompt.SetActive(canGrab);
            releasePrompt.SetActive(holding);
        }
    }
}

