using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Cinemachine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class CharacterProfile
{
    public string nameEnglish;
    public string namePersian;
    public Sprite portrait;
}

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance { get; private set; }
    public static bool cutscenesDisabled = false;

    [Header("Global Settings")]
    public bool isPersianLanguage = true;

    [Header("Character Profiles System")]
    public CharacterProfile knightProfile;
    public CharacterProfile archerProfile;

    [Header("Global Typography Settings")]
    public float defaultNameFontSize = 40f;
    public float defaultDialogueFontSize = 36f;
    public float persianDefaultFontSize = 45f; // سایز مخصوص زبان فارسی
    public Color defaultNameColor = new Color(0.85f, 0.85f, 0.85f, 1f);
    public Color defaultDialogueColor = Color.black;

    [Header("Global Fonts (English)")]
    public TMP_FontAsset englishNameFont;
    public TMP_FontAsset englishDialogueFont;

    [Header("Global Fonts (Persian)")]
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

    [Header("UI References - Inventory Panels")]
    public CanvasGroup leftInventoryPanel;
    public CanvasGroup rightInventoryPanel;
    public float panelFadeDuration = 0.5f;

    [Header("Camera Reference")]
    public CinemachineCamera cmCutscene;

    public bool isPlaying = false;

    private List<CutsceneEvent> currentEvents;
    private int currentEventIndex = 0;
    private bool isAnimatingText = false;
    private bool isWaitingForMovement = false;
    private bool isSplitCutscene = false;
    private Coroutine panelFadeCoroutine;
    private Coroutine typeTextCoroutine;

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
        if (PlayerPrefs.HasKey("Language"))
        {
            isPersianLanguage = PlayerPrefs.GetInt("Language", 1) == 1;
        }

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (cmCutscene != null) cmCutscene.Priority = 0;
    }

    private void Update()
    {
        if (!isPlaying) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetMouseButtonDown(0))
        {
            if (isWaitingForMovement) return;

            if (isAnimatingText)
            {
                if (typeTextCoroutine != null) StopCoroutine(typeTextCoroutine);
                typeTextCoroutine = null;
                ShowAllCharacters();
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
        if (cutscenesDisabled) return;
        if (events == null || events.Count == 0) return;

        currentEvents = events;
        currentEventIndex = -1;
        isPlaying = true;

        if (panelFadeCoroutine != null) StopCoroutine(panelFadeCoroutine);
        panelFadeCoroutine = StartCoroutine(FadeInventoryPanels(0f));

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

    private IEnumerator FadeInventoryPanels(float targetAlpha)
    {
        float startAlphaLeft = leftInventoryPanel != null ? leftInventoryPanel.alpha : targetAlpha;
        float startAlphaRight = rightInventoryPanel != null ? rightInventoryPanel.alpha : targetAlpha;

        float t = 0f;
        while (t < panelFadeDuration)
        {
            t += Time.deltaTime;
            float normalizedTime = t / panelFadeDuration;

            if (leftInventoryPanel != null)
                leftInventoryPanel.alpha = Mathf.Lerp(startAlphaLeft, targetAlpha, normalizedTime);

            if (rightInventoryPanel != null)
                rightInventoryPanel.alpha = Mathf.Lerp(startAlphaRight, targetAlpha, normalizedTime);

            yield return null;
        }

        if (leftInventoryPanel != null) leftInventoryPanel.alpha = targetAlpha;
        if (rightInventoryPanel != null) rightInventoryPanel.alpha = targetAlpha;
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
            case CutsceneEventType.WideCameraShot:
                TriggerWideShot(currentEvent);
                break;
        }
    }

    private void PlayDialogue(CutsceneEvent evt)
    {
        dialoguePanel.SetActive(true);

        string currentName = "";
        Sprite currentPortrait = null;

        if (evt.speakerType == SpeakerType.Knight && knightProfile != null)
        {
            currentName = isPersianLanguage ? knightProfile.namePersian : knightProfile.nameEnglish;
            currentPortrait = knightProfile.portrait;
        }
        else if (evt.speakerType == SpeakerType.Archer && archerProfile != null)
        {
            currentName = isPersianLanguage ? archerProfile.namePersian : archerProfile.nameEnglish;
            currentPortrait = archerProfile.portrait;
        }
        else
        {
            currentName = isPersianLanguage ? evt.speakerNamePersian : evt.speakerNameEnglish;
            currentPortrait = evt.speakerPortrait;
        }

        bool usePersian = isPersianLanguage && !string.IsNullOrWhiteSpace(evt.persianText);
        string currentText = usePersian ? evt.persianText : evt.englishText;

        TMP_FontAsset currentNameFont = usePersian ? (persianNameFont ?? englishNameFont) : (englishNameFont ?? persianNameFont);
        TMP_FontAsset currentDialogueFont = usePersian ? (persianDialogueFont ?? englishDialogueFont) : (englishDialogueFont ?? persianDialogueFont);

        // تنظیم سایز داینامیک بر اساس زبان
        float baseNameSize = usePersian ? persianDefaultFontSize : defaultNameFontSize;
        float baseDialogueSize = usePersian ? persianDefaultFontSize : defaultDialogueFontSize;

        float finalNameSize = evt.overrideTypography ? evt.nameFontSize : baseNameSize;
        float finalDialogueSize = evt.overrideTypography ? evt.dialogueFontSize : baseDialogueSize;

        Color finalNameColor = evt.overrideTypography ? evt.nameColor : defaultNameColor;
        Color finalDialogueColor = evt.overrideTypography ? evt.dialogueColor : defaultDialogueColor;

        dialogueText.font = currentDialogueFont;
        dialogueText.fontSize = finalDialogueSize;
        dialogueText.color = finalDialogueColor;
        dialogueText.alignment = usePersian ? TextAlignmentOptions.TopRight : TextAlignmentOptions.TopLeft;

        leftPortraitImage.gameObject.SetActive(false);
        leftNameText.gameObject.SetActive(false);
        rightPortraitImage.gameObject.SetActive(false);
        rightNameText.gameObject.SetActive(false);

        TextMeshProUGUI activeNameText = evt.portraitOnRight ? rightNameText : leftNameText;
        Image activePortraitImage = evt.portraitOnRight ? rightPortraitImage : leftPortraitImage;

        activeNameText.gameObject.SetActive(true);
        activeNameText.text = currentName;
        activeNameText.font = currentNameFont;
        activeNameText.fontSize = finalNameSize;
        activeNameText.color = finalNameColor;
        activeNameText.alignment = TextAlignmentOptions.Center;

        if (currentPortrait != null)
        {
            activePortraitImage.gameObject.SetActive(true);
            activePortraitImage.sprite = currentPortrait;
        }

        if (typeTextCoroutine != null) StopCoroutine(typeTextCoroutine);
        typeTextCoroutine = StartCoroutine(TypeText(currentText));
    }

    private IEnumerator TypeText(string text)
    {
        isAnimatingText = true;

        // ۱. اول متن رو خام می‌دیم تا یونیتی بر اساس کادر بشکندش
        dialogueText.text = text;
        dialogueText.ForceMeshUpdate();

        TMP_TextInfo textInfo = dialogueText.textInfo;

        bool isActualPersian = isPersianLanguage && IsPersianText(text);

        // ۲. حل مشکل جابجایی خطوط فارسی به صورت کاملاً داینامیک!
        if (isActualPersian && textInfo.lineCount > 1)
        {
            string correctedText = "";

            // خطوط رو از پایین به بالا می‌خونیم
            for (int i = textInfo.lineCount - 1; i >= 0; i--)
            {
                int firstCharIdx = textInfo.lineInfo[i].firstCharacterIndex;
                int lastCharIdx = textInfo.lineInfo[i].lastCharacterIndex;

                if (firstCharIdx >= 0 && lastCharIdx >= firstCharIdx)
                {
                    // گرفتن ایندکس دقیق کاراکترها در رشته متنی اصلی
                    int startStringIdx = textInfo.characterInfo[firstCharIdx].index;
                    int endStringIdx = textInfo.characterInfo[lastCharIdx].index;
                    int length = endStringIdx - startStringIdx + 1;

                    if (startStringIdx >= 0 && startStringIdx + length <= text.Length)
                    {
                        correctedText += text.Substring(startStringIdx, length).Trim() + "\n";
                    }
                }
            }

            correctedText = correctedText.TrimEnd('\n');

            // متن اصلاح شده رو اعمال می‌کنیم
            dialogueText.text = correctedText;
            dialogueText.ForceMeshUpdate();
            textInfo = dialogueText.textInfo; // آپدیت تکست اینفو برای انیمیشن تایپ
        }

        SetAllCharactersAlpha(textInfo, 0);

        // انیمیشن تایپ از راست به چپ برای فارسی، و چپ به راست برای انگلیسی
        if (isActualPersian)
        {
            for (int i = 0; i < textInfo.lineCount; i++)
            {
                int firstChar = textInfo.lineInfo[i].firstCharacterIndex;
                int lastChar = textInfo.lineInfo[i].lastCharacterIndex;

                for (int j = lastChar; j >= firstChar; j--)
                {
                    if (!textInfo.characterInfo[j].isVisible) continue;

                    ShowCharacter(textInfo, j);
                    dialogueText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
                    yield return new WaitForSeconds(0.03f);
                }
            }
        }
        else
        {
            for (int i = 0; i < textInfo.characterCount; i++)
            {
                if (!textInfo.characterInfo[i].isVisible) continue;

                ShowCharacter(textInfo, i);
                dialogueText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
                yield return new WaitForSeconds(0.03f);
            }
        }

        isAnimatingText = false;
    }

    private void SetAllCharactersAlpha(TMP_TextInfo textInfo, byte alpha)
    {
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            if (!textInfo.characterInfo[i].isVisible) continue;

            int materialIndex = textInfo.characterInfo[i].materialReferenceIndex;
            int vertexIndex = textInfo.characterInfo[i].vertexIndex;
            Color32[] vertexColors = textInfo.meshInfo[materialIndex].colors32;

            vertexColors[vertexIndex + 0].a = alpha;
            vertexColors[vertexIndex + 1].a = alpha;
            vertexColors[vertexIndex + 2].a = alpha;
            vertexColors[vertexIndex + 3].a = alpha;
        }
        dialogueText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
    }

    private void ShowCharacter(TMP_TextInfo textInfo, int charIndex)
    {
        int materialIndex = textInfo.characterInfo[charIndex].materialReferenceIndex;
        int vertexIndex = textInfo.characterInfo[charIndex].vertexIndex;
        Color32[] vertexColors = textInfo.meshInfo[materialIndex].colors32;

        vertexColors[vertexIndex + 0].a = 255;
        vertexColors[vertexIndex + 1].a = 255;
        vertexColors[vertexIndex + 2].a = 255;
        vertexColors[vertexIndex + 3].a = 255;
    }

    private void ShowAllCharacters()
    {
        if (dialogueText.textInfo != null)
        {
            SetAllCharactersAlpha(dialogueText.textInfo, 255);
        }
    }

    private bool IsPersianText(string str)
    {
        if (string.IsNullOrEmpty(str)) return false;
        foreach (char c in str)
        {
            if (c >= 0x0600 && c <= 0x06FF) return true;
        }
        return false;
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

            LensSettings lens = cmCutscene.Lens;
            lens.OrthographicSize = evt.focusZoomSize;
            cmCutscene.Lens = lens;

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

    private void TriggerWideShot(CutsceneEvent evt)
    {
        dialoguePanel.SetActive(false);

        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.ForceMergeForCutscene();
            isSplitCutscene = false;
        }

        if (cmCutscene != null)
        {
            if (evt.wideShotTarget != null)
            {
                cmCutscene.Follow = evt.wideShotTarget;
            }

            LensSettings lens = cmCutscene.Lens;
            lens.OrthographicSize = evt.wideShotZoomSize;
            cmCutscene.Lens = lens;

            cmCutscene.Priority = 20;
        }

        NextEvent();
    }

    private void EndCutscene()
    {
        isPlaying = false;
        dialoguePanel.SetActive(false);

        if (panelFadeCoroutine != null) StopCoroutine(panelFadeCoroutine);
        panelFadeCoroutine = StartCoroutine(FadeInventoryPanels(1f));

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

    public void DisableAllCutscenes()
    {
        cutscenesDisabled = true;

        if (isPlaying)
        {
            if (panelFadeCoroutine != null) StopCoroutine(panelFadeCoroutine);
            if (typeTextCoroutine != null) StopCoroutine(typeTextCoroutine);
            isAnimatingText = false;
            isWaitingForMovement = false;

            EndCutscene();
        }
        else
        {
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            if (cmCutscene != null) cmCutscene.Priority = 0;
        }

        DistanceCutsceneTrigger[] distTriggers = Object.FindObjectsByType<DistanceCutsceneTrigger>();
        foreach (var dt in distTriggers)
        {
            if (dt != null) dt.enabled = false;
        }

        CutsceneActivator[] activators = Object.FindObjectsByType<CutsceneActivator>();
        foreach (var ca in activators)
        {
            if (ca != null) ca.enabled = false;
        }

        ManualCutsceneTrigger[] manualTriggers = Object.FindObjectsByType<ManualCutsceneTrigger>();
        foreach (var mt in manualTriggers)
        {
            if (mt != null) mt.enabled = false;
        }

        if (PlayerStateMachine.ActivePlayers != null)
        {
            foreach (var player in PlayerStateMachine.ActivePlayers)
            {
                if (player != null)
                {
                    player.SetCutsceneMode(false);
                }
            }
        }
    }
}