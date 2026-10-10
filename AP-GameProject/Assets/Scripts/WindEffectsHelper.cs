using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// هلپر و تولیدکننده جلوه‌های ویژه بصری باد برای مهارت دوم آرچر:
/// پالت رنگی منطبق دقیق بر هاله دش آرچر: سبز-آبی تورکوایز (Color(0.3f, 1f, 0.6f)) به همراه هسته سفید-فیروزه‌ای درخشان
/// </summary>
public static class WindEffectsHelper
{
    // پالت دقیق هاله دش آرچر (PlayerStateMachine: Color(0.3f, 1f, 0.6f))
    public static readonly Color COLOR_CORE = new Color(0.85f, 1f, 0.93f, 1f);       // هسته درخشان سفید-سبزآبی
    public static readonly Color COLOR_TURQUOISE = new Color(0.3f, 1f, 0.6f, 1f);     // رنگ سبز-آبی اصلی دش آرچر
    public static readonly Color COLOR_BREEZE = new Color(0.3f, 1f, 0.6f, 0.5f);     // هاله شفاف نسیم باد
    public static readonly Color COLOR_FADE = new Color(0.12f, 0.82f, 0.48f, 0f);    // محوشدگی انتهای جریان هوا

    private static Material spriteDefaultMat;

    public static Material GetSpriteDefaultMaterial()
    {
        if (spriteDefaultMat == null)
        {
            Shader s = Shader.Find("Sprites/Default");
            if (s == null) s = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
            if (s == null) s = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            spriteDefaultMat = new Material(s);
        }
        return spriteDefaultMat;
    }

    /// <summary>
    /// پخش صدای کشیده‌تر و سنگین‌تر شلیک تیر بدون نیاز به فایل صوتی جدید (کاهش طبیعی پیچ صدا)
    /// </summary>
    public static void PlayElongatedShotSound(AudioSource source, AudioClip clip, float pitch = 0.78f)
    {
        if (source == null || clip == null) return;

        GameObject tempAudio = new GameObject("TempAudio_HeavyShot");
        tempAudio.transform.position = source.transform.position;

        AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
        tempSource.clip = clip;
        tempSource.volume = source.volume > 0 ? source.volume : 1f;
        tempSource.pitch = pitch; // با کاهش پیچ، صدا کشیده‌تر، عمیق‌تر و سنگین‌تر پخش می‌شود
        tempSource.spatialBlend = source.spatialBlend;
        tempSource.outputAudioMixerGroup = source.outputAudioMixerGroup;
        tempSource.Play();

        float playDuration = (clip.length / Mathf.Max(0.1f, pitch)) + 0.1f;
        Object.Destroy(tempAudio, playDuration);
    }

    /// <summary>
    /// تولید افکت انفجار دایره‌ای باد در نقطه اصابت تیر
    /// </summary>
    public static void SpawnWindExplosion(Vector3 position, float radius, PlayerStateMachine.PlayerType shooterType = PlayerStateMachine.PlayerType.Archer)
    {
        GameObject explosionObj = new GameObject("WindExplosionEffect");
        explosionObj.transform.position = position;

        WindExplosionController controller = explosionObj.AddComponent<WindExplosionController>();
        controller.Initialize(radius, shooterType);
    }

    /// <summary>
    /// تولید افکت پرتاب صوتی و فوران آیرودینامیک باد در دهانه پرتاب کمان (Sonic Wind Burst)
    /// </summary>
    public static void SpawnMuzzleBurst(Vector3 position, Vector2 direction)
    {
        GameObject burstObj = new GameObject("WindMuzzleBurstEffect");
        burstObj.transform.position = position;

        WindMuzzleBurstController controller = burstObj.AddComponent<WindMuzzleBurstController>();
        controller.Initialize(direction);
    }

    /// <summary>
    /// ایجاد هاله مکش هوا و تراکم فشار باد در نوک کمان در حین شارژ کشیدن کمان
    /// </summary>
    public static GameObject CreateChargeAura(Transform parent, Vector3 localOffset)
    {
        GameObject auraObj = new GameObject("WindChargeAura");
        auraObj.transform.SetParent(parent);
        auraObj.transform.localPosition = localOffset;

        WindBowChargeController controller = auraObj.AddComponent<WindBowChargeController>();
        controller.Initialize();
        return auraObj;
    }
}

/// <summary>
/// کنترلر افکت کشیدن و شارژ کمان آرچر (جمع‌وجور و متمرکز در نوک کمان):
/// افکت کوچک و ظریف بدون ضربدر سفید با مکش هوا و امواج فشرده‌سازی در نوک پیکان
/// </summary>
public class WindBowChargeController : MonoBehaviour
{
    private const int STREAM_COUNT = 3;
    private List<LineRenderer> suctionStreams = new List<LineRenderer>();
    private LineRenderer pressureRing;

    private float animTimer = 0f;
    private float currentProgress = 0f;
    private Vector3 targetTipPosition = Vector3.zero;

    public void Initialize()
    {
        // ۱. جریان‌های مکش هوای ظریف و کوچک به سمت نوک کمان
        for (int i = 0; i < STREAM_COUNT; i++)
        {
            GameObject streamObj = new GameObject($"SuctionStream_{i}");
            streamObj.transform.SetParent(transform);
            streamObj.transform.localPosition = Vector3.zero;

            LineRenderer lr = streamObj.AddComponent<LineRenderer>();
            lr.material = WindEffectsHelper.GetSpriteDefaultMaterial();
            lr.useWorldSpace = true;
            lr.positionCount = 8;
            lr.startWidth = 0.045f;
            lr.endWidth = 0.01f;
            lr.sortingLayerName = "Layer 2";
            lr.sortingOrder = 95;

            suctionStreams.Add(lr);
        }

        // ۲. حلقه کوچک موج انقباضی فشار هوا در نوک تیر (بدون ضربدر)
        GameObject ringObj = new GameObject("PressureRing");
        ringObj.transform.SetParent(transform);
        ringObj.transform.localPosition = Vector3.zero;

        pressureRing = ringObj.AddComponent<LineRenderer>();
        pressureRing.material = WindEffectsHelper.GetSpriteDefaultMaterial();
        pressureRing.useWorldSpace = true;
        pressureRing.loop = true;
        pressureRing.positionCount = 24;
        pressureRing.startWidth = 0.035f;
        pressureRing.endWidth = 0.035f;
        pressureRing.sortingLayerName = "Layer 2";
        pressureRing.sortingOrder = 96;
    }

    public void UpdateCharge(Vector3 tipWorldPos, Vector2 aimDir, float progress)
    {
        targetTipPosition = tipWorldPos;
        currentProgress = Mathf.Clamp01(progress);
    }

    private void Update()
    {
        animTimer += Time.deltaTime;
        Vector3 center = targetTipPosition != Vector3.zero ? targetTipPosition : transform.position;

        // ۱. به‌روزرسانی جریان‌های مکش هوا (کوچک و متمرکز در نوک کمان)
        for (int i = 0; i < suctionStreams.Count; i++)
        {
            if (suctionStreams[i] == null) continue;

            float phase = i * (Mathf.PI * 2f / STREAM_COUNT) + (animTimer * 3.4f);
            int count = suctionStreams[i].positionCount;

            for (int p = 0; p < count; p++)
            {
                float t = (float)p / (count - 1); // 0 = بیرون، 1 = نوک کمان
                // شعاع بهینه و کوچک: حداکثر ۰.۴۵ واحد
                float r = Mathf.Lerp(0.38f + (0.12f * currentProgress), 0.03f, t);
                float angle = phase + (t * 2.5f);

                Vector3 pt = center + new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * (r * 0.7f), 0f);
                suctionStreams[i].SetPosition(p, pt);
            }

            float alpha = Mathf.Lerp(0.3f, 0.85f, currentProgress);
            Color startCol = new Color(WindEffectsHelper.COLOR_TURQUOISE.r, WindEffectsHelper.COLOR_TURQUOISE.g, WindEffectsHelper.COLOR_TURQUOISE.b, 0f);
            Color endCol = new Color(WindEffectsHelper.COLOR_CORE.r, WindEffectsHelper.COLOR_CORE.g, WindEffectsHelper.COLOR_CORE.b, alpha);
            suctionStreams[i].startColor = startCol;
            suctionStreams[i].endColor = endCol;
        }

        // ۲. حلقه موج انقباضی ظریف و کوچک فشار هوا در نوک تیر
        if (pressureRing != null)
        {
            float ringPhase = (animTimer * 2f) % 1f;
            float ringRadius = Mathf.Lerp(0.32f, 0.05f, ringPhase);
            float ringAlpha = Mathf.Sin(ringPhase * Mathf.PI) * Mathf.Lerp(0.25f, 0.7f, currentProgress);

            int segs = pressureRing.positionCount;
            for (int s = 0; s < segs; s++)
            {
                float a = s * (Mathf.PI * 2f / segs);
                Vector3 rPt = center + new Vector3(Mathf.Cos(a) * ringRadius, Mathf.Sin(a) * ringRadius, 0f);
                pressureRing.SetPosition(s, rPt);
            }

            Color rCol = new Color(WindEffectsHelper.COLOR_TURQUOISE.r, WindEffectsHelper.COLOR_TURQUOISE.g, WindEffectsHelper.COLOR_TURQUOISE.b, ringAlpha);
            pressureRing.startColor = rCol;
            pressureRing.endColor = rCol;
            pressureRing.startWidth = Mathf.Lerp(0.03f, 0.01f, ringPhase);
            pressureRing.endWidth = pressureRing.startWidth;
        }
    }
}

/// <summary>
/// کنترلر افکت فوران تندباد صوتی در لحظه شلیک کمان (Sonic Wind Muzzle Burst):
/// شامل یک هلال صوتی آیرودینامیک و ۲ نوار پرفشار با پالت سبز-آبی دش آرچر
/// </summary>
public class WindMuzzleBurstController : MonoBehaviour
{
    private Vector2 shotDirection;
    private float duration = 0.22f;
    private float timer = 0f;

    private LineRenderer sonicArc;
    private LineRenderer jetRibbonLeft;
    private LineRenderer jetRibbonRight;

    public void Initialize(Vector2 direction)
    {
        shotDirection = direction.normalized;
        timer = 0f;

        // ۱. هلال صوتی آیرودینامیک
        GameObject arcObj = new GameObject("SonicCrescentArc");
        arcObj.transform.SetParent(transform);
        arcObj.transform.localPosition = Vector3.zero;

        sonicArc = arcObj.AddComponent<LineRenderer>();
        sonicArc.material = WindEffectsHelper.GetSpriteDefaultMaterial();
        sonicArc.useWorldSpace = true;
        sonicArc.positionCount = 21;
        sonicArc.startWidth = 0.11f;
        sonicArc.endWidth = 0.01f;
        sonicArc.sortingLayerName = "Layer 2";
        sonicArc.sortingOrder = 108;

        // ۲. نوارهای پرفشار کناری
        jetRibbonLeft = CreateJetRibbon("JetLeft");
        jetRibbonRight = CreateJetRibbon("JetRight");

        Destroy(gameObject, duration + 0.04f);
    }

    private LineRenderer CreateJetRibbon(string name)
    {
        GameObject ribbonObj = new GameObject(name);
        ribbonObj.transform.SetParent(transform);
        ribbonObj.transform.localPosition = Vector3.zero;

        LineRenderer lr = ribbonObj.AddComponent<LineRenderer>();
        lr.material = WindEffectsHelper.GetSpriteDefaultMaterial();
        lr.useWorldSpace = true;
        lr.positionCount = 8;
        lr.startWidth = 0.07f;
        lr.endWidth = 0.01f;
        lr.sortingLayerName = "Layer 2";
        lr.sortingOrder = 107;
        return lr;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float progress = Mathf.Clamp01(timer / duration);
        float easeOut = 1f - Mathf.Pow(1f - progress, 2.4f);
        float alpha = Mathf.Lerp(0.95f, 0f, progress);

        float baseAngle = Mathf.Atan2(shotDirection.y, shotDirection.x);
        Vector3 origin = transform.position + (Vector3)(shotDirection * (easeOut * 0.65f));

        if (sonicArc != null)
        {
            int count = sonicArc.positionCount;
            float arcSpan = 100f * Mathf.Deg2Rad;
            float arcRadius = Mathf.Lerp(0.25f, 1.15f, easeOut);

            for (int i = 0; i < count; i++)
            {
                float prog = (float)i / (count - 1);
                float a = baseAngle - (arcSpan * 0.5f) + (prog * arcSpan);
                float forwardOffset = Mathf.Cos((prog - 0.5f) * Mathf.PI) * 0.2f * arcRadius;
                Vector3 pt = origin + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * arcRadius + (Vector3)(shotDirection * forwardOffset);
                sonicArc.SetPosition(i, pt);
            }

            Color arcCol = new Color(WindEffectsHelper.COLOR_CORE.r, WindEffectsHelper.COLOR_CORE.g, WindEffectsHelper.COLOR_CORE.b, alpha);
            sonicArc.startColor = arcCol;
            sonicArc.endColor = new Color(WindEffectsHelper.COLOR_TURQUOISE.r, WindEffectsHelper.COLOR_TURQUOISE.g, WindEffectsHelper.COLOR_TURQUOISE.b, 0f);
            sonicArc.startWidth = Mathf.Lerp(0.11f, 0.02f, progress);
            sonicArc.endWidth = 0.005f;
        }

        UpdateJetRibbon(jetRibbonLeft, 1f, easeOut, alpha, baseAngle);
        UpdateJetRibbon(jetRibbonRight, -1f, easeOut, alpha, baseAngle);
    }

    private void UpdateJetRibbon(LineRenderer lr, float sideSign, float easeOut, float alpha, float baseAngle)
    {
        if (lr == null) return;
        int count = lr.positionCount;
        Vector2 normal = new Vector2(-shotDirection.y, shotDirection.x) * sideSign;
        float dist = Mathf.Lerp(0.2f, 1.3f, easeOut);

        for (int i = 0; i < count; i++)
        {
            float prog = (float)i / (count - 1);
            float offsetNormal = Mathf.Lerp(0.12f, 0.4f, prog) * sideSign;
            Vector3 pt = transform.position + (Vector3)(shotDirection * (dist * prog)) + (Vector3)(normal * offsetNormal);
            lr.SetPosition(i, pt);
        }

        Color c = new Color(WindEffectsHelper.COLOR_TURQUOISE.r, WindEffectsHelper.COLOR_TURQUOISE.g, WindEffectsHelper.COLOR_TURQUOISE.b, alpha * 0.8f);
        lr.startColor = c;
        lr.endColor = new Color(c.r, c.g, c.b, 0f);
        lr.startWidth = Mathf.Lerp(0.06f, 0.015f, easeOut);
        lr.endWidth = 0.005f;
    }
}

/// <summary>
/// کنترلر افکت انفجار دایره‌ای باد با پالت هاله دش آرچر
/// </summary>
public class WindExplosionController : MonoBehaviour
{
    private float targetRadius = 2.4f;
    private float duration = 0.36f;
    private float timer = 0f;

    private LineRenderer shockwaveRing;
    private const int BLADE_COUNT = 4;
    private List<LineRenderer> whirlwindBlades = new List<LineRenderer>();
    private const int MOTE_COUNT = 6;
    private List<LineRenderer> airMotes = new List<LineRenderer>();
    private List<Vector2> moteDirections = new List<Vector2>();

    public void Initialize(float radius, PlayerStateMachine.PlayerType shooterType)
    {
        targetRadius = Mathf.Max(1.4f, radius);
        timer = 0f;

        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.ShakeCameraForPlayer(shooterType);
        }

        // ۱. موج شوک دایره‌ای باد
        GameObject ringObj = new GameObject("ShockwaveRing");
        ringObj.transform.SetParent(transform);
        ringObj.transform.localPosition = Vector3.zero;

        shockwaveRing = ringObj.AddComponent<LineRenderer>();
        shockwaveRing.material = WindEffectsHelper.GetSpriteDefaultMaterial();
        shockwaveRing.useWorldSpace = true;
        shockwaveRing.loop = true;
        shockwaveRing.positionCount = 36;
        shockwaveRing.startWidth = 0.15f;
        shockwaveRing.endWidth = 0.15f;
        shockwaveRing.sortingLayerName = "Layer 2";
        shockwaveRing.sortingOrder = 115;

        // ۲. پره‌های هلالی گردباد چرخنده
        for (int i = 0; i < BLADE_COUNT; i++)
        {
            GameObject bladeObj = new GameObject($"Blade_{i}");
            bladeObj.transform.SetParent(transform);
            bladeObj.transform.localPosition = Vector3.zero;

            LineRenderer lr = bladeObj.AddComponent<LineRenderer>();
            lr.material = WindEffectsHelper.GetSpriteDefaultMaterial();
            lr.useWorldSpace = true;
            lr.positionCount = 14;
            lr.startWidth = 0.11f;
            lr.endWidth = 0.015f;
            lr.sortingLayerName = "Layer 2";
            lr.sortingOrder = 116;

            whirlwindBlades.Add(lr);
        }

        // ۳. پرتاب ریزبارقه‌های بریده‌شده باد
        for (int m = 0; m < MOTE_COUNT; m++)
        {
            GameObject moteObj = new GameObject($"Mote_{m}");
            moteObj.transform.SetParent(transform);
            moteObj.transform.localPosition = Vector3.zero;

            LineRenderer ml = moteObj.AddComponent<LineRenderer>();
            ml.material = WindEffectsHelper.GetSpriteDefaultMaterial();
            ml.useWorldSpace = true;
            ml.positionCount = 2;
            ml.startWidth = 0.05f;
            ml.endWidth = 0.01f;
            ml.sortingLayerName = "Layer 2";
            ml.sortingOrder = 114;

            float ang = (m * (360f / MOTE_COUNT) + Random.Range(-15f, 15f)) * Mathf.Deg2Rad;
            moteDirections.Add(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)));
            airMotes.Add(ml);
        }

        Destroy(gameObject, duration + 0.05f);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float progress = Mathf.Clamp01(timer / duration);
        float easeOut = 1f - Mathf.Pow(1f - progress, 2.5f);
        float alpha = Mathf.Lerp(1f, 0f, progress);

        Vector3 center = transform.position;

        if (shockwaveRing != null)
        {
            float curRadius = Mathf.Lerp(0.2f, targetRadius, easeOut);
            int segs = shockwaveRing.positionCount;
            for (int s = 0; s < segs; s++)
            {
                float a = s * (Mathf.PI * 2f / segs);
                Vector3 pt = center + new Vector3(Mathf.Cos(a) * curRadius, Mathf.Sin(a) * curRadius, 0f);
                shockwaveRing.SetPosition(s, pt);
            }

            Color ringCol = new Color(WindEffectsHelper.COLOR_CORE.r, WindEffectsHelper.COLOR_CORE.g, WindEffectsHelper.COLOR_CORE.b, alpha * 0.9f);
            shockwaveRing.startColor = ringCol;
            shockwaveRing.endColor = new Color(WindEffectsHelper.COLOR_TURQUOISE.r, WindEffectsHelper.COLOR_TURQUOISE.g, WindEffectsHelper.COLOR_TURQUOISE.b, alpha * 0.5f);
            shockwaveRing.startWidth = Mathf.Lerp(0.15f, 0.02f, easeOut);
            shockwaveRing.endWidth = shockwaveRing.startWidth;
        }

        float rotAngle = timer * 480f * Mathf.Deg2Rad;
        for (int i = 0; i < whirlwindBlades.Count; i++)
        {
            if (whirlwindBlades[i] == null) continue;

            float baseAngle = i * (Mathf.PI * 2f / BLADE_COUNT) + rotAngle;
            int count = whirlwindBlades[i].positionCount;
            float maxR = Mathf.Lerp(0.3f, targetRadius * 0.88f, easeOut);

            for (int p = 0; p < count; p++)
            {
                float prog = (float)p / (count - 1);
                float a = baseAngle + (prog * 45f * Mathf.Deg2Rad);
                float r = maxR * prog;
                Vector3 pt = center + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
                whirlwindBlades[i].SetPosition(p, pt);
            }

            Color bladeCol = new Color(WindEffectsHelper.COLOR_CORE.r, WindEffectsHelper.COLOR_CORE.g, WindEffectsHelper.COLOR_CORE.b, alpha);
            Color tailCol = new Color(WindEffectsHelper.COLOR_TURQUOISE.r, WindEffectsHelper.COLOR_TURQUOISE.g, WindEffectsHelper.COLOR_TURQUOISE.b, 0f);
            whirlwindBlades[i].startColor = bladeCol;
            whirlwindBlades[i].endColor = tailCol;
            whirlwindBlades[i].startWidth = Mathf.Lerp(0.1f, 0.02f, progress);
            whirlwindBlades[i].endWidth = 0.01f;
        }

        for (int m = 0; m < airMotes.Count; m++)
        {
            if (airMotes[m] == null) continue;

            float startD = Mathf.Lerp(0.1f, targetRadius * 0.6f, easeOut);
            float endD = Mathf.Lerp(0.3f, targetRadius * 1.05f, easeOut);

            Vector3 sPt = center + (Vector3)(moteDirections[m] * startD);
            Vector3 ePt = center + (Vector3)(moteDirections[m] * endD);

            airMotes[m].SetPosition(0, sPt);
            airMotes[m].SetPosition(1, ePt);

            Color mCol = new Color(WindEffectsHelper.COLOR_TURQUOISE.r, WindEffectsHelper.COLOR_TURQUOISE.g, WindEffectsHelper.COLOR_TURQUOISE.b, alpha * 0.7f);
            airMotes[m].startColor = mCol;
            airMotes[m].endColor = new Color(mCol.r, mCol.g, mCol.b, 0f);
        }
    }
}
