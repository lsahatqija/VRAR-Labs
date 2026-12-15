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
            // TODO 2: Keep the chevron above the object's world position and
            // facing the viewer. Use blue when a free target allows hand grabs,
            // and magenta otherwise. Hint: see HandGrabEnabled and isSelected.
        }
    }
}
