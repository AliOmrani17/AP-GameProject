using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Cinemachine;
using System.Collections;
using System.Collections.Generic;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance { get; private set; }

    [Header("Global Settings")]
    public bool isPersianLanguage = true;

    [Header("Global Typography (English)")]
    public TMP_FontAsset englishNameFont;
    public TMP_FontAsset englishDialogueFont;

    [Header("Global Typography (Persian)")]
    public TMP_FontAsset persianNameFont;
    public TMP_FontAsset persianDialogueFont;

    [Header("UI References - Main")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    [Header("UI References - Left Layout")]
    public Image leftPortraitImage;
    public TextMeshProUGUI leftNameText;

    [Header("UI References - Right Layout")]
    public Image rightPortraitImage;
    public TextMeshProUGUI rightNameText;

    [Header("Camera Reference")]
    public CinemachineCamera cmCutscene;

    private List<CutsceneEvent> currentEvents;
    private int currentEventIndex = 0;
    private bool isPlaying = false;
    private bool isAnimatingText = false;
    private bool isWaitingForMovement = false;
    private bool isSplitCutscene = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (cmCutscene != null) cmCutscene.Priority = 0;
    }

    private void Update()
    {
        if (!isPlaying) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (isWaitingForMovement) return;

            if (isAnimatingText)
            {
                StopAllCoroutines();
                dialogueText.maxVisibleCharacters = dialogueText.text.Length;
                isAnimatingText = false;
            }
            else
            {
                NextEvent();
            }
        }
    }

    public void StartCutscene(List<CutsceneEvent> events)
    {
        if (events == null || events.Count == 0) return;

        currentEvents = events;
        currentEventIndex = -1;
        isPlaying = true;

        if (DynamicSplitScreen.Instance != null)
        {
            isSplitCutscene = DynamicSplitScreen.Instance.IsCurrentlySplit;
            DynamicSplitScreen.Instance.SetCutsceneState(true);
        }

        foreach (var player in PlayerStateMachine.ActivePlayers)
        {
            player.SetCutsceneMode(true);
        }

        NextEvent();
    }

    private void NextEvent()
    {
        currentEventIndex++;

        if (currentEventIndex >= currentEvents.Count)
        {
            EndCutscene();
            return;
        }

        CutsceneEvent currentEvent = currentEvents[currentEventIndex];

        switch (currentEvent.eventType)
        {
            case CutsceneEventType.Dialogue:
                PlayDialogue(currentEvent);
                break;
            case CutsceneEventType.MoveCharacter:
                StartCoroutine(MoveCharacterRoutine(currentEvent));
                break;
            case CutsceneEventType.CameraFocus:
                FocusCamera(currentEvent);
                break;
            case CutsceneEventType.PlayAnimation:
                StartCoroutine(PlayAnimationRoutine(currentEvent));
                break;
        }
    }

    private void PlayDialogue(CutsceneEvent evt)
    {
        dialoguePanel.SetActive(true);

        string currentName = isPersianLanguage ? evt.speakerNamePersian : evt.speakerNameEnglish;
        string currentText = isPersianLanguage ? evt.persianText : evt.englishText;
        TMP_FontAsset currentNameFont = isPersianLanguage ? persianNameFont : englishNameFont;
        TMP_FontAsset currentDialogueFont = isPersianLanguage ? persianDialogueFont : englishDialogueFont;

        dialogueText.font = currentDialogueFont;
        dialogueText.fontSize = evt.dialogueFontSize;
        dialogueText.color = evt.dialogueColor;
        dialogueText.alignment = isPersianLanguage ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;

        leftPortraitImage.gameObject.SetActive(false);
        leftNameText.gameObject.SetActive(false);
        rightPortraitImage.gameObject.SetActive(false);
        rightNameText.gameObject.SetActive(false);

        TextMeshProUGUI activeNameText = evt.portraitOnRight ? rightNameText : leftNameText;
        Image activePortraitImage = evt.portraitOnRight ? rightPortraitImage : leftPortraitImage;

        activeNameText.gameObject.SetActive(true);
        activeNameText.text = currentName;
        activeNameText.font = currentNameFont;
        activeNameText.fontSize = evt.nameFontSize;
        activeNameText.color = evt.nameColor;
        activeNameText.alignment = isPersianLanguage ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;

        if (evt.speakerPortrait != null)
        {
            activePortraitImage.gameObject.SetActive(true);
            activePortraitImage.sprite = evt.speakerPortrait;
        }

        StartCoroutine(TypeText(currentText));
    }

    private IEnumerator TypeText(string text)
    {
        isAnimatingText = true;

        dialogueText.text = text;
        dialogueText.maxVisibleCharacters = 0;

        for (int i = 0; i <= text.Length; i++)
        {
            dialogueText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(0.03f);
        }

        isAnimatingText = false;
    }

    private IEnumerator MoveCharacterRoutine(CutsceneEvent evt)
    {
        isWaitingForMovement = true;
        dialoguePanel.SetActive(false);

        if (evt.characterToMove != null && evt.targetMovePosition != null)
        {
            while (Vector3.Distance(evt.characterToMove.position, evt.targetMovePosition.position) > 0.05f)
            {
                evt.characterToMove.position = Vector3.MoveTowards(
                    evt.characterToMove.position,
                    evt.targetMovePosition.position,
                    evt.moveSpeed * Time.deltaTime
                );
                yield return null;
            }
        }

        isWaitingForMovement = false;
        NextEvent();
    }

    private void FocusCamera(CutsceneEvent evt)
    {
        if (isSplitCutscene)
        {
            NextEvent();
            return;
        }

        dialoguePanel.SetActive(false);

        if (cmCutscene != null && evt.cameraTarget != null)
        {
            cmCutscene.Follow = evt.cameraTarget;
            cmCutscene.Priority = 20;
        }

        NextEvent();
    }

    private IEnumerator PlayAnimationRoutine(CutsceneEvent evt)
    {
        dialoguePanel.SetActive(false);

        if (evt.characterToAnimate != null && !string.IsNullOrEmpty(evt.animationStateName))
        {
            PlayerStateMachine psm = evt.characterToAnimate.GetComponent<PlayerStateMachine>();
            if (psm != null && psm.CutsceneState != null)
            {
                psm.CutsceneState.PlayCustomAnimation(evt.animationStateName);
            }
            else
            {
                Animator anim = evt.characterToAnimate.GetComponent<Animator>();
                if (anim != null) anim.Play(evt.animationStateName);
            }
        }

        yield return new WaitForSeconds(evt.waitTimeAfterAnimation);
        NextEvent();
    }

    private void EndCutscene()
    {
        isPlaying = false;
        dialoguePanel.SetActive(false);

        if (cmCutscene != null)
        {
            cmCutscene.Priority = 0;
        }

        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.SetCutsceneState(false);
        }

        foreach (var player in PlayerStateMachine.ActivePlayers)
        {
            player.SetCutsceneMode(false);
        }
    }
}