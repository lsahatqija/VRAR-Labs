using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

namespace Workshop
{
    public sealed class SwitchTravel : XRBaseGrabTransformer
    {
        [SerializeField] private Transform upperStop;
        [SerializeField] private Transform lowerStop;

        private float grabOffset;

        // Measure the actual handle pose so the puzzle can read it after release.
        public float Value => Mathf.Clamp01(ProjectOntoRail(transform.position));

        public override void OnGrab(XRGrabInteractable grabInteractable)
        {
            base.OnGrab(grabInteractable);
            var hand = grabInteractable.firstInteractorSelecting;
            // Use the tracked interactor pose so far-grab attachment offsets
            // cannot change the lever's starting point or return position.
            grabOffset = Value - ProjectOntoRail(hand.transform.position);
        }

        public override void Process(XRGrabInteractable grabInteractable,
            XRInteractionUpdateOrder.UpdatePhase updatePhase, ref Pose targetPose,
            ref Vector3 localScale)
        {
            var hand = grabInteractable.firstInteractorSelecting;
            if (hand == null)
                return;

            float travel = ProjectOntoRail(hand.transform.position);
            targetPose.position = Vector3.Lerp(upperStop.position, lowerStop.position, travel + grabOffset);
            targetPose.rotation = upperStop.rotation;
        }

        private float ProjectOntoRail(Vector3 point)
        {
            Vector3 rail = lowerStop.position - upperStop.position;
            return Vector3.Dot(point - upperStop.position, rail) / rail.sqrMagnitude;
        }
    }
}
