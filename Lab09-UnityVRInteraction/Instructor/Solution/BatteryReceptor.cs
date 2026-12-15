using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Workshop
{
    public sealed class BatteryReceptor : XRSocketInteractor
    {
        public HandGrabbable InstalledBattery { get; private set; }
        public bool IsOccupied => InstalledBattery != null;

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);

            if (InstalledBattery == null && args.interactableObject is HandGrabbable battery)
            {
                InstalledBattery = battery;
                battery.HandGrabEnabled = false;
            }
        }

        public override bool CanSelect(IXRSelectInteractable interactable)
        {
            if (interactable is not HandGrabbable battery)
                return false;

            bool accept = InstalledBattery == null
                ? battery.HandGrabEnabled : InstalledBattery == battery;
            return accept && base.CanSelect(interactable);
        }
    }
}
