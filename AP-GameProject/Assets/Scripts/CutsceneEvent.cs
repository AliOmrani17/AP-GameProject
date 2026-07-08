using UnityEngine;
using TMPro;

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

    [Header("Bilingual Dialogue Settings")]
    public string speakerNameEnglish;
    public string speakerNamePersian;

    [TextArea(2, 5)]
    public string englishText;

    [TextArea(2, 5)]
    public string persianText;

    public Sprite speakerPortrait;

    [Header("Typography Overrides")]
    public float nameFontSize = 50f;
    public float dialogueFontSize = 45f;

    [Header("Movement Settings")]
    public Transform characterToMove;
    public Transform targetMovePosition;
    public float moveSpeed = 5f;

    [Header("Camera Settings")]
    public Transform cameraTarget;
}