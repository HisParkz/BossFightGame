using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialougue Setting")]
    public bool isOpen;
    [SerializeField] private Image speaker_Sprite;
    public TMP_Text nameText;
    public TMP_Text dialogueText;
    [Header("Speed Setting")]
    public float speed_Text;
    [Header("Panel Animation")]
    public Animator animator;

    [Header("Choice UI")]
    public GameObject choicePanel;
    public Button[] choiceButtons;
    public TMP_Text[] choiceButtonTexts;

    private Dialogue currentDialogue;
    private int currentNodeIndex = 0;
    private bool isTyping = false;

    public UnityEvent event_EndDialogue;
    void Start()
    {
        // Hide choice panel OnStart
        if (choicePanel != null) choicePanel.SetActive(false);
    }

    private void Update()
    {
        // Check for left-click input when the dialogue is open
        if (Input.GetMouseButtonDown(0) && isOpen)
        {
            // Prevent clicking through if the choice panel is currently active
            if (choicePanel != null && choicePanel.activeSelf) return;

            // If text is still typing, skip to the full sentence immediately
            if (isTyping)
            {
                StopAllCoroutines();
                DialogueNode currentNode = currentDialogue.dialogueNodes[currentNodeIndex];
                dialogueText.text = currentNode.sentence;
                isTyping = false;

                // Check if this node has choices right after skipping the typing animation
                if (currentNode.choices != null && currentNode.choices.Length > 0)
                {
                    DisplayChoices(currentNode.choices);
                }
            }
            else
            {
                DialogueNode currentNode = currentDialogue.dialogueNodes[currentNodeIndex];

                // If this node is marked as an end node, close dialogue on click
                if (currentNode.isEndNode)
                {
                    EndDialogue();
                    return;
                }

                // Only move to the next node if there are no choices
                if (currentNode.choices == null || currentNode.choices.Length == 0)
                {
                    currentNodeIndex++;
                    PlayNode(currentNodeIndex);
                }
            }
        }
    }

    public void StartDialogue(Dialogue dialogue) // Play First dialogue and Popup Panel anim
    {
        isOpen = true;
        currentDialogue = dialogue;
        currentNodeIndex = 0;
        
        if (animator != null) // Play Start Anim
        {
            animator.CrossFadeInFixedTime("Start_Text", 0.15f);
        }

        PlayNode(currentNodeIndex);
    }

    public void PlayNode(int index)
    {
        // If index exceeds total nodes, end the dialogue
        if (index >= currentDialogue.dialogueNodes.Length)
        {
            EndDialogue();
            return;
        }

        currentNodeIndex = index;
        DialogueNode node = currentDialogue.dialogueNodes[currentNodeIndex];

        nameText.text = node.speakerName;
        UpdateSprite(node.speaker_Sprite);

        StopAllCoroutines();
        StartCoroutine(TypeSentence(node.sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = "";

        // Typewriter effect character by character
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(speed_Text);
        }
        isTyping = false;

        // Automatically display choices after typing finishes naturally (if any)
        DialogueNode node = currentDialogue.dialogueNodes[currentNodeIndex];
        if (node.choices != null && node.choices.Length > 0)
        {
            DisplayChoices(node.choices);
        }
    }

    void DisplayChoices(DialogueChoice[] choices) // Show Choices Panel
    {
        if (choicePanel == null) return;

        // Activate the choice panel container
        choicePanel.SetActive(true);

        // Configure choice buttons based on available data
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (i < choices.Length)
            {
                choiceButtons[i].gameObject.SetActive(true);
                choiceButtonTexts[i].text = choices[i].choiceText;

                int targetIndex = choices[i].targetNodeIndex;
                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].onClick.AddListener(() => OnChoiceSelected(targetIndex));
            }
            else
            {
                // Hide unused buttons
                choiceButtons[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnChoiceSelected(int targetNodeIndex) // Jump To Target Dialogue and Hide Choice Panel
    {
        choicePanel.SetActive(false);
        PlayNode(targetNodeIndex);
    }

    void EndDialogue() // Play Popdown Panel anim
    {
        isOpen = false;
        if (choicePanel != null) choicePanel.SetActive(false);

        if (animator != null) // Play End Anim
        {
            animator.CrossFadeInFixedTime("End_Text", 0.15f);
        }
        event_EndDialogue?.Invoke();
    }
    void UpdateSprite(Sprite newSprite)
    {
        if(speaker_Sprite == null) { return; }
        speaker_Sprite.sprite = newSprite;
    }
}