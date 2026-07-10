using UnityEngine;
using TMPro;

public enum CutsceneEventType
{
    Dialogue,
    MoveCharacter,
    CameraFocus,
    PlayAnimation,
    WideCameraShot
}

public enum SpeakerType
{
    Custom,
    Knight,
    Archer
}

[System.Serializable]
public class CutsceneEvent
{
    public CutsceneEventType eventType;

    [Header("Speaker Selection")]
    public SpeakerType speakerType = SpeakerType.Custom;

    [Header("Custom Speaker Settings (If Custom Selected)")]
    public string speakerNameEnglish;
    public string speakerNamePersian;
    public Sprite speakerPortrait;

    [Header("Dialogue Content")]
    [TextArea(2, 5)]
    public string englishText;

    [TextArea(2, 5)]
    public string persianText;

    public bool portraitOnRight = false;

    [Header("Typography Overrides")]
    public bool overrideTypography = false;
    public float nameFontSize = 40f;
    public float dialogueFontSize = 36f;
    public Color nameColor = new Color(0.85f, 0.85f, 0.85f, 1f);
    public Color dialogueColor = Color.black;

    [Header("Movement Settings")]
    public Transform characterToMove;
    public Transform targetMovePosition;
    public float moveSpeed = 5f;

    [Header("Camera Settings")]
    public Transform cameraTarget;
    public float focusZoomSize = 4f;

    [Header("Wide Shot Settings")]
    public Transform wideShotTarget;
    public float wideShotZoomSize = 12f;

    [Header("Animation Settings")]
    public Transform characterToAnimate;
    public string animationStateName;
    public float waitTimeAfterAnimation = 1f;
}