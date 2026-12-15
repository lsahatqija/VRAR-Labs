using UnityEngine;

namespace Workshop
{
    public sealed class ChevronFeedback : MonoBehaviour
    {
        [SerializeField] private HandGrabbable target;
        [SerializeField] private Renderer[] chevronPieces;
        [SerializeField] private Material availableMaterial;
        [SerializeField] private Material unavailableMaterial;
        [SerializeField] private float height;
        [SerializeField] private Transform viewer;

        private void LateUpdate()
        {
            transform.position = target.transform.position + Vector3.up * height;
            var awayFromViewer = transform.position - viewer.position;
            if (awayFromViewer.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(awayFromViewer, Vector3.up);

            var material = target.HandGrabEnabled && !target.isSelected
                ? availableMaterial : unavailableMaterial;
            foreach (var piece in chevronPieces)
                piece.sharedMaterial = material;
        }
    }
}
