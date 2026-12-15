using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Workshop
{
    public sealed class HandGrabbable : XRGrabInteractable
    {
        [SerializeField] private bool handGrabEnabled = true;

        public bool HandGrabEnabled
        {
            get => handGrabEnabled;
            set => handGrabEnabled = value;
        }

        public override bool IsSelectableBy(IXRSelectInteractor interactor)
        {
            bool handCanSelect = HandGrabEnabled && (!isSelected || IsSelected(interactor)
                || firstInteractorSelecting is XRSocketInteractor);
            return (interactor is XRSocketInteractor || handCanSelect)
                && base.IsSelectableBy(interactor);
        }

        public override bool IsHoverableBy(IXRHoverInteractor interactor)
        {
            return (interactor is XRSocketInteractor || HandGrabEnabled)
                && base.IsHoverableBy(interactor);
        }
    }
}
