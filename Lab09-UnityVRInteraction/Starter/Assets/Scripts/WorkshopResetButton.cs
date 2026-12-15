using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Workshop
{
    [RequireComponent(typeof(XRSimpleInteractable))]
    public sealed class WorkshopResetButton : MonoBehaviour
    {
        [SerializeField] private Transform buttonCap;

        private XRSimpleInteractable interactable;
        private bool resetting;

        private void Awake()
        {
            interactable = GetComponent<XRSimpleInteractable>();
        }

        private void OnEnable()
        {
            interactable.selectEntered.AddListener(Press);
        }

        private void OnDisable()
        {
            interactable.selectEntered.RemoveListener(Press);
        }

        private void Press(SelectEnterEventArgs args)
        {
            if (resetting)
                return;

            resetting = true;
            StartCoroutine(ReloadWorkshop());
        }

        private IEnumerator ReloadWorkshop()
        {
            buttonCap.localPosition += Vector3.forward * .025f;
            yield return new WaitForSecondsRealtime(.15f);
            SceneManager.LoadSceneAsync(gameObject.scene.buildIndex);
        }
    }
}
