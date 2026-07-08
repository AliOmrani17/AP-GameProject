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

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Image portraitImage;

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
                string fullText = isPersianLanguage ? currentEvents[currentEventIndex].persianText : currentEvents[currentEventIndex].englishText;
                dialogueText.text = fullText;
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
        }
    }

    private void PlayDialogue(CutsceneEvent evt)
    {
        dialoguePanel.SetActive(true);

        nameText.text = isPersianLanguage ? evt.speakerNamePersian : evt.speakerNameEnglish;
        string textToType = isPersianLanguage ? evt.persianText : evt.englishText;

        nameText.font = isPersianLanguage ? persianNameFont : englishNameFont;
        dialogueText.font = isPersianLanguage ? persianDialogueFont : englishDialogueFont;

        nameText.fontSize = evt.nameFontSize;
        dialogueText.fontSize = evt.dialogueFontSize;

        if (evt.speakerPortrait != null)
        {
            portraitImage.gameObject.SetActive(true);
            portraitImage.sprite = evt.speakerPortrait;
        }
        else
        {
            portraitImage.gameObject.SetActive(false);
        }

        StartCoroutine(TypeText(textToType));
    }

    private IEnumerator TypeText(string text)
    {
        isAnimatingText = true;
        dialogueText.text = "";

        foreach (char c in text.ToCharArray())
        {
            dialogueText.text += c;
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