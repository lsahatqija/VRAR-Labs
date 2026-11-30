using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public sealed class WorkLight : MonoBehaviour
{
    [SerializeField] private Light beam;
    private IXRSelectInteractable installedBattery;
    private bool isOn;

    public void OnBatteryInserted(SelectEnterEventArgs args)
    {
        // TODO 1: Use the event args to store the interactable the socket selected.
    }

    public void OnActivated(ActivateEventArgs args)
    {
        // TODO 2: If the socket is empty, leave the flashlight alone.
        // Otherwise, toggle the switch state and update the beam to match.
    }

    public void OnBatteryRemoved(SelectExitEventArgs args)
    {
        // TODO 3: Check whether the interactable that left is the installed battery.
        // If it is, clear the battery reference, reset the switch, and turn off the beam.
    }
}
