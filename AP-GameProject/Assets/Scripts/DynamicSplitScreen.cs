using UnityEngine;
using Unity.Cinemachine;

public class DynamicSplitScreen : MonoBehaviour
{
    [Header("Players")]
    public Transform knight;
    public Transform archer;

    [Header("Split Settings")]
    public float splitDistance = 15f;
    public float splitSpeed = 2f;

    [Header("Unity Cameras")]
    public Camera camLeft;
    public Camera camRight;

    [Header("Cinemachine Cameras")]
    public CinemachineCamera cmShared;
    public CinemachineCamera cmKnight;
    public CinemachineCamera cmArcher;

    private float currentSplit = 0f;

    void Start()
    {
        // دوربین اول تمام صفحه است
        camLeft.rect = new Rect(0, 0, 1, 1);

        // ✨ ترفند حل مشکل: به جای صفر کردن عرض، دوربین رو موقتاً خاموش می‌کنیم
        camRight.enabled = false;

        cmShared.Priority = 10;
        cmKnight.Priority = 0;
        cmArcher.Priority = 0;
    }

    void Update()
    {
        float distance = Vector3.Distance(knight.position, archer.position);
        float targetSplit = (distance > splitDistance) ? 1f : 0f;

        if (distance > splitDistance)
        {
            cmShared.Priority = 0;
            cmKnight.Priority = 10;
            cmArcher.Priority = 10;
        }
        else
        {
            cmShared.Priority = 10;
            cmKnight.Priority = 0;
            cmArcher.Priority = 0;
        }

        currentSplit = Mathf.Lerp(currentSplit, targetSplit, Time.deltaTime * splitSpeed);

        // ✨ جلوگیری از باگ SendMouseEvents یونیتی
        if (currentSplit < 0.001f) // وقتی پرده کاملاً بسته است
        {
            camRight.enabled = false;
            camLeft.rect = new Rect(0, 0, 1, 1);
        }
        else // وقتی پرده در حال باز شدن یا باز است
        {
            camRight.enabled = true; // دوربین روشن می‌شود

            float leftWidth = 1f - (currentSplit * 0.5f);
            camLeft.rect = new Rect(0, 0, leftWidth, 1);

            float rightX = 1f - (currentSplit * 0.5f);
            float rightWidth = currentSplit * 0.5f;
            camRight.rect = new Rect(rightX, 0, rightWidth, 1);
        }
    }
}