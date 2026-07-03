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
        camLeft.rect = new Rect(0, 0, 1, 1);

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

        if (currentSplit < 0.001f) 
        {
            camRight.enabled = false;
            camLeft.rect = new Rect(0, 0, 1, 1);
        }
        else 
        {
            camRight.enabled = true; 

            float leftWidth = 1f - (currentSplit * 0.5f);
            camLeft.rect = new Rect(0, 0, leftWidth, 1);

            float rightX = 1f - (currentSplit * 0.5f);
            float rightWidth = currentSplit * 0.5f;
            camRight.rect = new Rect(rightX, 0, rightWidth, 1);
        }
    }
}