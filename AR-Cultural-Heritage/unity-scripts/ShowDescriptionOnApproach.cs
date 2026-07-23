using UnityEngine;

public class ShowDescriptionOnApproach : MonoBehaviour
{
    public GameObject descriptionUI; // assign your Panel here

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MainCamera")) // AR camera enters trigger
        {
            descriptionUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("MainCamera")) // AR camera leaves trigger
        {
            descriptionUI.SetActive(false);
        }
    }
}
