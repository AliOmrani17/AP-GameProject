using UnityEngine;
using Unity.Cinemachine;

public class DynamicSplitScreen : MonoBehaviour
{
    [Header("Players")]
    public Transform knight;
    public Transform archer;

    [Header("Split Settings")]
    public float splitDistance = 15f;
    public float splitSpeed = 10f;

    [Header("Lens Zoom Settings")]
    public float normalOrthoSize = 5f;
    public float verticalSplitOrthoSize = 3.5f;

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

    void Start()
    {
        if (camKnight != null) camKnight.rect = new Rect(0, 0, 1, 1);
        if (camArcher != null) camArcher.enabled = false;

        if (cmShared) cmShared.Priority = 10;
        if (cmKnight) cmKnight.Priority = 0;
        if (cmArcher) cmArcher.Priority = 0;

        if (dividerCanvasGroup) dividerCanvasGroup.alpha = 0;

        SetOrthoSize(cmKnight, normalOrthoSize);
        SetOrthoSize(cmArcher, normalOrthoSize);
    }

    void Update()
    {
        if (knight == null || archer == null) return;

        Vector3 diff = archer.position - knight.position;
        float distance = diff.magnitude;

        bool shouldSplit = distance > splitDistance;
        float targetSplit = shouldSplit ? 1f : 0f;

        if (shouldSplit && !isSplit)
        {
            isSplit = true;
            splitIsHorizontal = Mathf.Abs(diff.x) > Mathf.Abs(diff.y);

            // جهت رو همینجا موقع اسپلیت قفل می‌کنیم تا موقع جمع شدن دوربیبن‌ها قاطی نکنه
            if (splitIsHorizontal) knightIsFirst = diff.x > 0;
            else knightIsFirst = diff.y > 0;

            if (cmShared) cmShared.Priority = 0;
            if (cmKnight) cmKnight.Priority = 10;
            if (cmArcher) cmArcher.Priority = 10;
        }
        else if (!shouldSplit && isSplit)
        {
            isSplit = false;
            if (cmShared) cmShared.Priority = 10;
            if (cmKnight) cmKnight.Priority = 0;
            if (cmArcher) cmArcher.Priority = 0;
        }

        // حرکت نرم با سرعت بالا
        currentSplit = Mathf.Lerp(currentSplit, targetSplit, Time.deltaTime * splitSpeed);

        // اصلاح بخش زووم (دیگه کل ساختار لنز رو نیو نمی‌کنیم که دوربین خراب بشه)
        float currentOrthoTarget = (isSplit && !splitIsHorizontal) ? verticalSplitOrthoSize : normalOrthoSize;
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

        // مدیریت زمان‌بندی خط وسط
        if (dividerCanvasGroup != null)
        {
            if (shouldSplit)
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
            if (knightIsFirst) // نایت سمت چپ، آرچر سمت راست
            {
                camKnight.rect = new Rect(0, 0, Mathf.Lerp(1f, 0.5f, splitVal), 1);
                float archerX = Mathf.Lerp(1f, 0.5f, splitVal);
                camArcher.rect = new Rect(archerX, 0, 0.5f, 1);
                seamPos = archerX;
            }
            else // نایت سمت راست، آرچر سمت چپ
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
            if (knightIsFirst) // نایت پایین، آرچر بالا
            {
                camKnight.rect = new Rect(0, 0, 1, Mathf.Lerp(1f, 0.5f, splitVal));
                float archerY = Mathf.Lerp(1f, 0.5f, splitVal);
                camArcher.rect = new Rect(0, archerY, 1, 0.5f);
                seamPos = archerY;
            }
            else // نایت بالا، آرچر پایین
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