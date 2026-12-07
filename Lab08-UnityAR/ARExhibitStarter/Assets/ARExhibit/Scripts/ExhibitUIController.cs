using UnityEngine;
using UnityEngine.UI;

public sealed class ExhibitUIController : MonoBehaviour
{
    [SerializeField] private ExhibitData exhibit;
    [SerializeField] private GameObject panel;
    [SerializeField] private Text title;
    [SerializeField] private Text description;
    [SerializeField] private Text status;

    public void OpenInfo()
    {
        title.text = exhibit.title;
        description.text = exhibit.description;
        panel.SetActive(true);
    }

    public void CloseInfo() => panel.SetActive(false);

    public void SetStatus(string message) => status.text = message;
}
