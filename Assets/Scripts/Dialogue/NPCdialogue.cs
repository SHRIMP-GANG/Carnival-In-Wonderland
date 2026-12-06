using UnityEngine;

public class NPC : MonoBehaviour
{
    public DialogueData dialogue;
    public GameObject prompt;

    private bool playerNear;
    void Update()
    {
        bool canTalk = playerNear && !DialogueManager.Instance.IsTalking;
        if(prompt) prompt.SetActive(canTalk);

        if(canTalk && Input.GetKey(KeyCode.E))
        {
            DialogueManager.Instance.StartDialogue(dialogue);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerNear = true; 
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }
}
