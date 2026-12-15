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

        private bool lightLatched;

        private void Update()
        {
            // TODO 4: Unlock the switch only after both receptors are occupied.
            // Hint: use the same HandGrabEnabled property as the chevrons.

            // TODO 5: When the unlocked switch reaches the down threshold,
            // latch the light on for the rest of the session.
            // Hint: SwitchTravel.Value measures progress from top to bottom.
        }
    }
}
