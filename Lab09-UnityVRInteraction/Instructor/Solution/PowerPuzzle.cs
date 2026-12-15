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
            switchHandle.HandGrabEnabled = receptorA.IsOccupied && receptorB.IsOccupied;
            if (!lightLatched && switchHandle.HandGrabEnabled && switchTravel.Value >= downThreshold)
            {
                lightLatched = true;
                targetLight.enabled = true;
            }
        }
    }
}
