using UnityEngine;

public class DescriptionUI : MonoBehaviour
{
    public GameObject descriptionPanel;

    public void ToggleDescription()
    {
        if (descriptionPanel != null)
        {
            descriptionPanel.SetActive(!descriptionPanel.activeSelf);
        }
    }
}
