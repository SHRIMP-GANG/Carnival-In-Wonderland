using System.Collections;
using TMPro;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Rendering.MaterialUpgrader;
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text dialogueText;
    public float typeSpeed = 0.03f;
    public bool IsTalking { get; private set; }
    private DialogueData current;
    private int index;
    private bool typing;
    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }
    void Update()
    {
        if (!IsTalking)
        {
            return;
        }
        if (Input.GetKey(KeyCode.Space))
        {
            if (typing) SkipTyping();
            else NextLine();
        }
    }

    public void StartDialogue(DialogueData data)
    {
        StopAllCoroutines();
        current = data;
        index = 0;
        IsTalking = true;
        panel.SetActive(true);
        nameText.text = data.name;
        StartCoroutine(TypeLine());
    }
    IEnumerator TypeLine()
    {
        typing = true;
        dialogueText.text = "";

        foreach (char c in current.lines[index])
        {
            dialogueText.text += c; 
            yield return new WaitForSeconds(typeSpeed);
        }

        FinishLine();
    }

    void FinishLine()
    {
        typing = false;
        if (index == current.lines.Length - 1)
        {
            EndDialogue();
        }
    }

    void SkipTyping()
    {
        StopAllCoroutines();
        dialogueText.text = current.lines[index];
        FinishLine();
    }

    void EndDialogue()
    {
        IsTalking = false;
        panel.SetActive(false);
    }

    void NextLine()
    {
        index++;
        if (index < current.lines.Length)
        {
            StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();
        }
    }
}
