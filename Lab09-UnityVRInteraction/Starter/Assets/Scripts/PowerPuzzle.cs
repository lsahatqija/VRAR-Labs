using UnityEngine;

namespace Workshop
{
    public sealed class PowerPuzzle : MonoBehaviour
    {
        [SerializeField] private BatteryReceptor receptorA;
        [SerializeField] private BatteryReceptor receptorB;
        [SerializeField] private HandGrabbable switchHandle;
        [SerializeField] private SwitchTravel switchTravel;
        [SerializeField] private Light targetLight;
        [SerializeField, Range(0f, 1f)] private float downThreshold = 0.9f;

        [SerializeField, Range(0f, 1f)] private float upThreshold = 0.05f;

        private void Update()
        {
            // TODO 4: Unlock the switch only after both receptors are occupied.
            // Hint: use the same HandGrabEnabled property as the chevrons.

            // TODO 5: Turn the light on at the unlocked switch's down threshold
            // and off again at its up threshold. Keep its state between the stops.
            // Hint: SwitchTravel.Value is 0 at the top and 1 at the bottom.
        }
    }
}
