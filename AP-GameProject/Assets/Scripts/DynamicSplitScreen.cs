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
    public float verticalSplitOrthoSize = 3.5f;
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
    private bool splitIsHorizontal = true;
    private bool knightIsFirst = true;

    private bool isInCutscene = false;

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
                splitIsHorizontal = Mathf.Abs(diff.x) > Mathf.Abs(diff.y);

                if (splitIsHorizontal) knightIsFirst = diff.x > 0;
                else knightIsFirst = diff.y > 0;

                if (cmShared) cmShared.Priority = 0;
                if (cmKnight) cmKnight.Priority = 10;
                if (cmArcher) cmArcher.Priority = 10;

                float initialOrtho = splitIsHorizontal ? normalOrthoSize : verticalSplitOrthoSize;
                SetOrthoSize(cmKnight, initialOrtho);
                SetOrthoSize(cmArcher, initialOrtho);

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

        if (!isInCutscene)
        {
            currentShouldSplit = distance > splitDistance;

            if (currentShouldSplit && !isSplit)
            {
                isSplit = true;
                splitIsHorizontal = Mathf.Abs(diff.x) > Mathf.Abs(diff.y);

                if (splitIsHorizontal) knightIsFirst = diff.x > 0;
                else knightIsFirst = diff.y > 0;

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

        float targetSplit = currentShouldSplit ? 1f : 0f;
        currentSplit = Mathf.Lerp(currentSplit, targetSplit, Time.deltaTime * splitSpeed);

        float currentOrthoTarget = normalOrthoSize;

        if (isInCutscene && isSplit)
        {
            currentOrthoTarget = cutsceneZoomSize;
        }
        else if (isSplit && !splitIsHorizontal)
        {
            currentOrthoTarget = verticalSplitOrthoSize;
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

        if (splitIsHorizontal)
        {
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
            UpdateDividerTransform(true, seamPos);
        }
        else
        {
            if (knightIsFirst)
            {
                camKnight.rect = new Rect(0, 0, 1, Mathf.Lerp(1f, 0.5f, splitVal));
                float archerY = Mathf.Lerp(1f, 0.5f, splitVal);
                camArcher.rect = new Rect(0, archerY, 1, 0.5f);
                seamPos = archerY;
            }
            else
            {
                camKnight.rect = new Rect(0, Mathf.Lerp(0f, 0.5f, splitVal), 1, Mathf.Lerp(1f, 0.5f, splitVal));
                float archerY = Mathf.Lerp(-0.5f, 0f, splitVal);
                camArcher.rect = new Rect(0, archerY, 1, 0.5f);
                seamPos = Mathf.Lerp(0f, 0.5f, splitVal);
            }
            UpdateDividerTransform(false, seamPos);
        }
    }

    void UpdateDividerTransform(bool isHorizontal, float seamPosition)
    {
        if (dividerLine == null) return;

        if (isHorizontal)
        {
            dividerLine.anchorMin = new Vector2(seamPosition, 0);
            dividerLine.anchorMax = new Vector2(seamPosition, 1);
            dividerLine.offsetMin = new Vector2(-2, 0);
            dividerLine.offsetMax = new Vector2(2, 0);
        }
        else
        {
            dividerLine.anchorMin = new Vector2(0, seamPosition);
            dividerLine.anchorMax = new Vector2(1, seamPosition);
            dividerLine.offsetMin = new Vector2(0, -2);
            dividerLine.offsetMax = new Vector2(0, 2);
        }
    }
}