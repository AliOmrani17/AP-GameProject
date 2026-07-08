using UnityEngine;

public enum CutsceneEventType
{
    Dialogue,
    MoveCharacter,
    CameraFocus
}

[System.Serializable]
public class CutsceneEvent
{
    public CutsceneEventType eventType;

    [Header("Dialogue Settings")]
    public string speakerName;
    [TextArea(2, 5)]
    public string dialogueText;
    public Sprite speakerPortrait;

    [Header("Movement Settings")]
    public Transform characterToMove;
    public Transform targetMovePosition;
    public float moveSpeed = 5f;

    [Header("Camera Settings")]
    public Transform cameraTarget;
}