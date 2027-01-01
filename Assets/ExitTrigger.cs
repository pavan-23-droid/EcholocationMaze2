using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    public GameUIManager uiManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.gameObject.name == "Player")
        {
            if (uiManager != null)
                uiManager.ShowVictory();
        }
    }
}