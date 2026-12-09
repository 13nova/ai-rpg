using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    public DialogueUI dialogueUI;
    public GameObject promptUI; // Текст "Нажмите E" (создай в Canvas, выключи)
    private bool _inRange = false;

    void Update()
    {
        if (_inRange && Input.GetKeyDown(KeyCode.E) && !dialogueUI.dialoguePanel.activeSelf)
        {
            promptUI.SetActive(false);
            dialogueUI.OpenDialogue();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("NPC")) // У кузнеца поставь тег "NPC"
        {
            _inRange = true;
            promptUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("NPC"))
        {
            _inRange = false;
            promptUI.SetActive(false);
        }
    }
}