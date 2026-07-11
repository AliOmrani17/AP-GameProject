using UnityEngine;
using Unity.Cinemachine;


public class DynamicSplitScreen : MonoBehaviour
{
    public static DynamicSplitScreen Instance { get; private set; }

    [Header("Players")]
    public Transform knight;
    public Transform archer;

    [Header("Split Settings")]
    public float splitDistance = 15f;
    public float splitSpeed = 10f;

    [Header("Lens Zoom Settings")]
    public float normalOrthoSize = 5f;
    public float cutsceneZoomSize = 3f;

    [Header("Unity Cameras")]
    public Camera camKnight;
    public Camera camArcher;

    [Header("Cinemachine Cameras")]
    public CinemachineCamera cmShared;
    public CinemachineCamera cmKnight;
    public CinemachineCamera cmArcher;

    [Header("UI Divider (Stroke)")]
    public RectTransform dividerLine;
    public CanvasGroup dividerCanvasGroup;

    private float currentSplit = 0f;
    private bool isSplit = false;
    private bool knightIsFirst = true;

    private bool isInCutscene = false;
    private bool isForceMerged = false;

    public bool IsCurrentlySplit => isSplit;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (knight != null && archer != null)
        {
            Vector3 diff = archer.position - knight.position;
            float distance = diff.magnitude;

            isSplit = distance > splitDistance;

            if (isSplit)
            {
                currentSplit = 1f;
                knightIsFirst = diff.x >= 0;

                if (cmShared) cmShared.Priority = 0;
                if (cmKnight) cmKnight.Priority = 10;
                if (cmArcher) cmArcher.Priority = 10;

                SetOrthoSize(cmKnight, normalOrthoSize);
                SetOrthoSize(cmArcher, normalOrthoSize);

                cmKnight.transform.position = new Vector3(knight.position.x, knight.position.y, cmKnight.transform.position.z);
                cmArcher.transform.position = new Vector3(archer.position.x, archer.position.y, cmArcher.transform.position.z);

                cmKnight.PreviousStateIsValid = false;
                cmArcher.PreviousStateIsValid = false;
            }
            else
            {
                currentSplit = 0f;

                if (cmShared) cmShared.Priority = 10;
                if (cmKnight) cmKnight.Priority = 0;
                if (cmArcher) cmArcher.Priority = 0;

                SetOrthoSize(cmKnight, normalOrthoSize);
                SetOrthoSize(cmArcher, normalOrthoSize);

                if (cmShared) cmShared.PreviousStateIsValid = false;
            }
        }
    }

    void Start()
    {
        if (camKnight != null) camKnight.rect = new Rect(0, 0, 1, 1);
        if (camArcher != null) camArcher.enabled = isSplit;

        if (dividerCanvasGroup)
        {
            dividerCanvasGroup.alpha = isSplit ? 1f : 0f;
        }

        UpdateScreen(currentSplit);
    }

    void Update()
    {
        if (knight == null || archer == null) return;

        Vector3 diff = archer.position - knight.position;
        float distance = diff.magnitude;

        bool currentShouldSplit = isSplit;

        if (!isInCutscene && !isForceMerged)
        {
            currentShouldSplit = distance > splitDistance;

            if (currentShouldSplit && !isSplit)
            {
                isSplit = true;
                knightIsFirst = diff.x >= 0;

                if (cmShared) cmShared.Priority = 0;
                if (cmKnight) cmKnight.Priority = 10;
                if (cmArcher) cmArcher.Priority = 10;
            }
            else if (!currentShouldSplit && isSplit)
            {
                isSplit = false;
                if (cmShared) cmShared.Priority = 10;
                if (cmKnight) cmKnight.Priority = 0;
                if (cmArcher) cmArcher.Priority = 0;
            }
        }
        else if (isForceMerged)
        {
            currentShouldSplit = false;
        }

        float targetSplit = currentShouldSplit ? 1f : 0f;
        currentSplit = Mathf.Lerp(currentSplit, targetSplit, Time.deltaTime * splitSpeed);

        float currentOrthoTarget = normalOrthoSize;

        if (isInCutscene && isSplit && !isForceMerged)
        {
            currentOrthoTarget = cutsceneZoomSize;
        }

        if (cmKnight)
        {
            LensSettings lens = cmKnight.Lens;
            lens.OrthographicSize = Mathf.Lerp(lens.OrthographicSize, currentOrthoTarget, Time.deltaTime * splitSpeed);
            cmKnight.Lens = lens;
        }

        if (cmArcher)
        {
            LensSettings lens = cmArcher.Lens;
            lens.OrthographicSize = Mathf.Lerp(lens.OrthographicSize, currentOrthoTarget, Time.deltaTime * splitSpeed);
            cmArcher.Lens = lens;
        }

        if (dividerCanvasGroup != null)
        {
            if (currentShouldSplit)
            {
                dividerCanvasGroup.alpha = (currentSplit > 0.85f) ? 1f : 0f;
            }
            else
            {
                dividerCanvasGroup.alpha = (currentSplit > 0.98f) ? 1f : 0f;
            }
        }

        UpdateScreen(currentSplit);
    }

    public void SetCutsceneState(bool state)
    {
        isInCutscene = state;
        if (!state)
        {
            isForceMerged = false;
        }
    }

    public void ForceMergeForCutscene()
    {
        isForceMerged = true;
        isSplit = false;

        if (cmShared) cmShared.Priority = 10;
        if (cmKnight) cmKnight.Priority = 0;
        if (cmArcher) cmArcher.Priority = 0;
    }

    void SetOrthoSize(CinemachineCamera cam, float size)
    {
        if (cam == null) return;
        LensSettings lens = cam.Lens;
        lens.OrthographicSize = size;
        cam.Lens = lens;
    }

    void UpdateScreen(float splitVal)
    {
        if (camKnight == null || camArcher == null) return;

        if (splitVal < 0.001f)
        {
            camArcher.enabled = false;
            camKnight.rect = new Rect(0, 0, 1, 1);
            return;
        }

        camArcher.enabled = true;
        float seamPos = 0f;

        if (knightIsFirst)
        {
            camKnight.rect = new Rect(0, 0, Mathf.Lerp(1f, 0.5f, splitVal), 1);
            float archerX = Mathf.Lerp(1f, 0.5f, splitVal);
            camArcher.rect = new Rect(archerX, 0, 0.5f, 1);
            seamPos = archerX;
        }
        else
        {
            camKnight.rect = new Rect(Mathf.Lerp(0f, 0.5f, splitVal), 0, Mathf.Lerp(1f, 0.5f, splitVal), 1);
            float archerX = Mathf.Lerp(-0.5f, 0f, splitVal);
            camArcher.rect = new Rect(archerX, 0, 0.5f, 1);
            seamPos = Mathf.Lerp(0f, 0.5f, splitVal);
        }

        UpdateDividerTransform(seamPos);
    }

    void UpdateDividerTransform(float seamPosition)
    {
        if (dividerLine == null) return;

        dividerLine.anchorMin = new Vector2(seamPosition, 0);
        dividerLine.anchorMax = new Vector2(seamPosition, 1);
        dividerLine.offsetMin = new Vector2(-2, 0);
        dividerLine.offsetMax = new Vector2(2, 0);
    }

    public void ShakeCameraForPlayer(PlayerStateMachine.PlayerType type)
    {
        // اگر صفحه اسپلیت اسکرین بود، فقط دوربین همان بازیکن می‌لرزد
        if (isSplit)
        {
            if (type == PlayerStateMachine.PlayerType.Knight && cmKnight != null)
            {
                var impulse = cmKnight.GetComponent<CinemachineImpulseSource>();
                impulse?.GenerateImpulse();
            }
            else if (type == PlayerStateMachine.PlayerType.Archer && cmArcher != null)
            {
                var impulse = cmArcher.GetComponent<CinemachineImpulseSource>();
                impulse?.GenerateImpulse();
            }
        }
        else // اگر صفحه یکی بود (Shared)، کل صفحه تکان می‌خورد
        {
            if (cmShared != null)
            {
                var impulse = cmShared.GetComponent<CinemachineImpulseSource>();
                impulse?.GenerateImpulse();
            }
        }
    }
}