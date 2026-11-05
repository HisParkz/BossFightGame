using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueChoice
{
    [TextArea(1, 2)]
    public string choiceText;       // Choice Text
    public int targetNodeIndex;     // After End Sentence Go To Dialogue Target ID
}

[System.Serializable]
public class DialogueNode
{
    public int nodeID;              // ID Reference
    public string speakerName;      // Name of speaker
    public Sprite speaker_Sprite;           // For Sprite Character

    [TextArea(3, 10)]
    public string sentence;         // Sentence Text

    public DialogueChoice[] choices; // Chioce 
    public bool isEndNode;
}

[System.Serializable]
public class Dialogue
{
    public string dialogueTitle;    // Dialogue Set
    public DialogueNode[] dialogueNodes; // Dialogue Nodes Have ID
}
