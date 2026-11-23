using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameState : MonoBehaviour
{
    public void OnShipDestroyed(GameObject ship)
    {
        if (ship.GetComponent<EnemyController>())
        {
            ShowMessage("Victory");
        }
        if (ship.GetComponent<PlayerController>())
        {
            ShowMessage("Defeat");
        }
    }

    void ShowMessage(string message)
    {
        TMP_Text TextObject = FindAnyObjectByType<TMP_Text>();
        TextObject.text = message;
        TextObject.enabled = true;
    }
}
