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

            // TODO 3: Recognize the accepted battery and record it here.
            // Make it unavailable to hands while leaving the socket's selection
            // intact. Hint: args.interactableObject and HandGrabEnabled.
            // In CanSelect, enforce your occupancy rule while allowing the
            // installed battery to remain selected by this socket.
        }
    }
}
