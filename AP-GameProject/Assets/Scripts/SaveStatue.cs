using UnityEngine;

public class SaveStatue : MonoBehaviour
{
    public ParticleSystem saveEffect;

    private float saveCooldown = 5f;
    private float nextSaveTime = 0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (Time.timeSinceLevelLoad < 1f) return;

        if (other.CompareTag("Player"))
        {
            if (Time.time >= nextSaveTime)
            {
                if (SaveManager.Instance != null)
                {
                    SaveManager.Instance.SaveGame();

                    if (saveEffect != null)
                    {
                        saveEffect.Play();
                    }

                    nextSaveTime = Time.time + saveCooldown;
                }
            }
        }
    }
}