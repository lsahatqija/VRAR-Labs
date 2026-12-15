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
            switchHandle.HandGrabEnabled = receptorA.IsOccupied && receptorB.IsOccupied;
            if (switchHandle.HandGrabEnabled && switchTravel.Value >= downThreshold)
                targetLight.enabled = true;
            else if (switchTravel.Value <= upThreshold)
                targetLight.enabled = false;
        }
    }
}
