using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// هلپر و کنترلر جلوه‌های ویژه خلاقانه، سینمایی و زیبای پرتاب سپر شوالیه:
/// پالت رنگی منطبق دقیق بر هاله دش شوالیه: آبی آسمانی / سایان الکتریکی (Color(0.3f, 0.7f, 1f))
/// شامل:
/// ۱. هاله پیش‌شارژ و آماده‌سازی پرتاب (Windup Surge Aura)
/// ۲. موج صوتی انفجاری دهانه پرتاب (Explosive Sonic Crescent Burst)
/// ۳. هاله تیغه‌های چرخنده انرژی دور سپر پرنده (Vortex Energy Sawblade Ring)
/// ۴. ردهای مارپیچی و دوگانه دنباله پرواز (Twin Spiral Vortex Trails)
/// ۵. بارقه‌های خردکننده اصابت (Impact Shock Sparks)
/// ۶. پالس مغناطیسی دریافت سپر (Catch Pulse & Flash)
/// </summary>
public static class KnightShieldEffectsHelper
{
    // پالت دقیق هاله دش شوالیه (PlayerStateMachine: Color(0.3f, 0.7f, 1f))
    public static readonly Color COLOR_CORE = new Color(0.90f, 0.96f, 1f, 1f);       // هسته درخشان سفید-آبی
    public static readonly Color COLOR_BLUE = new Color(0.3f, 0.7f, 1f, 1f);         // رنگ آبی الکتریکی اصلی دش شوالیه
    public static readonly Color COLOR_AURA = new Color(0.3f, 0.7f, 1f, 0.55f);      // هاله نیمه‌شفاف
    public static readonly Color COLOR_FADE = new Color(0.12f, 0.45f, 0.95f, 0f);    // محوشدگی انتهای انرژی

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
    /// ایجاد هاله تراکم انرژی در دست شوالیه هنگام آماده‌سازی پرتاب (Windup Phase)
    /// </summary>
    public static GameObject SpawnWindupAura(Transform parent, Vector3 localOffset, float duration = 0.28f)
    {
        GameObject auraObj = new GameObject("KnightShieldWindupAura");
        auraObj.transform.SetParent(parent);
        auraObj.transform.localPosition = localOffset;

        KnightShieldWindupController controller = auraObj.AddComponent<KnightShieldWindupController>();
        controller.Initialize(duration);
        return auraObj;
    }

    /// <summary>
    /// تولید افکت انفجاری هلال صوتی و برش هوایی در دهانه پرتاب سپر
    /// </summary>
    public static void SpawnThrowBurst(Vector3 position, Vector2 direction)
    {
        GameObject burstObj = new GameObject("KnightShieldThrowBurst");
        burstObj.transform.position = position;

        KnightShieldThrowBurstController controller = burstObj.AddComponent<KnightShieldThrowBurstController>();
        controller.Initialize(direction);
    }

    /// <summary>
    /// ایجاد تیغه‌های چرخنده انرژی و دنباله مارپیچی دور پرتابه سپر در حال پرواز
    /// </summary>
    public static void AttachShieldVortex(GameObject shieldObj)
    {
        if (shieldObj == null) return;
        KnightShieldVortexController vortex = shieldObj.AddComponent<KnightShieldVortexController>();
        vortex.Initialize();
    }

    /// <summary>
    /// تولید بارقه‌های ضربه پرانرژی هنگام اصابت سپر به دشمنان یا موانع
    /// </summary>
    public static void SpawnImpactSparks(Vector3 position)
    {
        GameObject sparkObj = new GameObject("KnightShieldImpactSparks");
        sparkObj.transform.position = position;

        KnightShieldImpactController controller = sparkObj.AddComponent<KnightShieldImpactController>();
        controller.Initialize();
    }

    /// <summary>
    /// تولید هاله پالس دایره‌ای هنگام بازگشت و دریافت سپر توسط شوالیه
    /// </summary>
    public static void SpawnCatchPulse(Vector3 position)
    {
        GameObject pulseObj = new GameObject("KnightShieldCatchPulse");
        pulseObj.transform.position = position;

        KnightShieldCatchController controller = pulseObj.AddComponent<KnightShieldCatchController>();
        controller.Initialize();
    }
}

/// <summary>
/// کنترلر هاله تمرکز انرژی در دست شوالیه در فاز ویندآپ (Windup Surge):
/// ایجاد حلقه‌های فشرده‌شونده انرژی و جریان‌های کشش به سمت دست شوالیه قبل از رهاسازی
/// </summary>
public class KnightShieldWindupController : MonoBehaviour
{
    private float totalDuration = 0.28f;
    private float timer = 0f;
    private LineRenderer ringA;
    private LineRenderer ringB;
    private const int SPARK_COUNT = 3;
    private List<LineRenderer> gatheringSparks = new List<LineRenderer>();

    public void Initialize(float duration)
    {
        totalDuration = duration;
        timer = 0f;

        // حلقه اول و دوم تمرکز انرژی با ابعاد ظریف و متمرکز در دست شوالیه
        ringA = CreateRing("RingA", 0.022f);
        ringB = CreateRing("RingB", 0.016f);

        // جریان‌های کشش انرژی
        for (int i = 0; i < SPARK_COUNT; i++)
        {
            GameObject sp = new GameObject($"GatherSpark_{i}");
            sp.transform.SetParent(transform);
            sp.transform.localPosition = Vector3.zero;

            LineRenderer lr = sp.AddComponent<LineRenderer>();
            lr.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
            lr.useWorldSpace = true;
            lr.positionCount = 6;
            lr.startWidth = 0.022f;
            lr.endWidth = 0.006f;
            lr.sortingLayerName = "Layer 2";
            lr.sortingOrder = 95;

            gatheringSparks.Add(lr);
        }

        Destroy(gameObject, totalDuration + 0.02f);
    }

    private LineRenderer CreateRing(string name, float width)
    {
        GameObject ro = new GameObject(name);
        ro.transform.SetParent(transform);
        ro.transform.localPosition = Vector3.zero;

        LineRenderer lr = ro.AddComponent<LineRenderer>();
        lr.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
        lr.useWorldSpace = true;
        lr.loop = true;
        lr.positionCount = 20;
        lr.startWidth = width;
        lr.endWidth = width;
        lr.sortingLayerName = "Layer 2";
        lr.sortingOrder = 96;
        return lr;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float prog = Mathf.Clamp01(timer / totalDuration);
        Vector3 center = transform.position;

        // انقباض حلقه‌ها به سمت نوک دست (شعاع ظریف و کاملاً متمرکز در دست)
        UpdateRingGeometry(ringA, center, Mathf.Lerp(0.18f, 0.03f, prog), prog);
        UpdateRingGeometry(ringB, center, Mathf.Lerp(0.12f, 0.02f, (prog * 1.3f) % 1f), prog);

        // جریان‌های انرژی به سمت مرکز
        for (int i = 0; i < gatheringSparks.Count; i++)
        {
            if (gatheringSparks[i] == null) continue;

            float phase = i * (Mathf.PI * 2f / SPARK_COUNT) + (timer * 6f);
            int pts = gatheringSparks[i].positionCount;

            for (int p = 0; p < pts; p++)
            {
                float t = (float)p / (pts - 1);
                float r = Mathf.Lerp(0.16f, 0.02f, t);
                float a = phase + (t * 2.2f);
                Vector3 pt = center + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * (r * 0.75f), 0f);
                gatheringSparks[i].SetPosition(p, pt);
            }

            Color sc = new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, Mathf.Lerp(0.3f, 0.95f, prog));
            gatheringSparks[i].startColor = new Color(sc.r, sc.g, sc.b, 0f);
            gatheringSparks[i].endColor = KnightShieldEffectsHelper.COLOR_CORE;
        }
    }

    private void UpdateRingGeometry(LineRenderer lr, Vector3 center, float radius, float prog)
    {
        if (lr == null) return;
        int count = lr.positionCount;
        for (int i = 0; i < count; i++)
        {
            float a = i * (Mathf.PI * 2f / count);
            Vector3 pt = center + new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f);
            lr.SetPosition(i, pt);
        }
        float alpha = Mathf.Sin(prog * Mathf.PI) * 0.9f;
        Color c = new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, alpha);
        lr.startColor = c;
        lr.endColor = c;
    }
}

/// <summary>
/// هاله چرخنده تیغه‌های انرژی دور سپر در حال پرواز (Vortex Energy Sawblade Ring):
/// ۴ پره هلالی درخشان که دور محور سپر با سرعت بالا می‌چرخند و حس یک دیسک تیغه‌ای برنده را ایجاد می‌کنند
/// </summary>
public class KnightShieldVortexController : MonoBehaviour
{
    private const int BLADE_COUNT = 4;
    private List<LineRenderer> vortexBlades = new List<LineRenderer>();
    private LineRenderer outerEnergyRim;
    private float spinAngle = 0f;
    private const float SPIN_SPEED = 620f; // سرعت چرخش هیجان‌انگیز تیغه‌ها
    private const float BLADE_RADIUS = 0.52f;

    // متغیر تایمر برای تولید حلقه‌های شکست صوتی در طول مسیر پرواز
    private float rippleTimer = 0f;

    public void Initialize()
    {
        // ۱. حلقه بیرونی انرژی درخشان
        GameObject rimObj = new GameObject("VortexRim");
        rimObj.transform.SetParent(transform);
        rimObj.transform.localPosition = Vector3.zero;

        outerEnergyRim = rimObj.AddComponent<LineRenderer>();
        outerEnergyRim.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
        outerEnergyRim.useWorldSpace = false;
        outerEnergyRim.loop = true;
        outerEnergyRim.positionCount = 24;
        outerEnergyRim.startWidth = 0.05f;
        outerEnergyRim.endWidth = 0.05f;
        outerEnergyRim.sortingLayerName = "Layer 2";
        outerEnergyRim.sortingOrder = 101;

        UpdateRimPoints();

        // ۲. چهار پره هلالی چرخان انرژی (Energy Sawblade Teeth)
        for (int i = 0; i < BLADE_COUNT; i++)
        {
            GameObject bObj = new GameObject($"VortexBlade_{i}");
            bObj.transform.SetParent(transform);
            bObj.transform.localPosition = Vector3.zero;

            LineRenderer lr = bObj.AddComponent<LineRenderer>();
            lr.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
            lr.useWorldSpace = false;
            lr.positionCount = 8;
            lr.startWidth = 0.08f;
            lr.endWidth = 0.015f;
            lr.sortingLayerName = "Layer 2";
            lr.sortingOrder = 102;

            vortexBlades.Add(lr);
        }
    }

    private void UpdateRimPoints()
    {
        if (outerEnergyRim == null) return;
        int count = outerEnergyRim.positionCount;
        for (int i = 0; i < count; i++)
        {
            float a = i * (Mathf.PI * 2f / count);
            Vector3 pt = new Vector3(Mathf.Cos(a) * BLADE_RADIUS, Mathf.Sin(a) * BLADE_RADIUS, 0f);
            outerEnergyRim.SetPosition(i, pt);
        }

        Color c = new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, 0.75f);
        outerEnergyRim.startColor = KnightShieldEffectsHelper.COLOR_CORE;
        outerEnergyRim.endColor = c;
    }

    private void Update()
    {
        spinAngle += SPIN_SPEED * Time.deltaTime;

        // چرخش پره‌های هلالی انرژی دور سپر
        for (int i = 0; i < vortexBlades.Count; i++)
        {
            if (vortexBlades[i] == null) continue;

            float baseA = (i * (360f / BLADE_COUNT) + spinAngle) * Mathf.Deg2Rad;
            int count = vortexBlades[i].positionCount;

            for (int p = 0; p < count; p++)
            {
                float prog = (float)p / (count - 1);
                float a = baseA + (prog * 52f * Mathf.Deg2Rad);
                float r = Mathf.Lerp(BLADE_RADIUS * 0.45f, BLADE_RADIUS * 1.05f, prog);
                Vector3 pt = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
                vortexBlades[i].SetPosition(p, pt);
            }

            vortexBlades[i].startColor = KnightShieldEffectsHelper.COLOR_CORE;
            vortexBlades[i].endColor = new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, 0f);
        }

        // تولید حلقه‌های پالس انرژی صوتی در طول پرواز
        rippleTimer -= Time.deltaTime;
        if (rippleTimer <= 0f)
        {
            rippleTimer = 0.08f;
            SpawnFlightRipple(transform.position);
        }
    }

    private void SpawnFlightRipple(Vector3 pos)
    {
        GameObject rip = new GameObject("ShieldFlightRipple");
        rip.transform.position = pos;

        LineRenderer lr = rip.AddComponent<LineRenderer>();
        lr.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
        lr.useWorldSpace = true;
        lr.loop = true;
        lr.positionCount = 18;
        lr.startWidth = 0.045f;
        lr.endWidth = 0.045f;
        lr.sortingLayerName = "Layer 2";
        lr.sortingOrder = 97;

        KnightShieldRippleFader fader = rip.AddComponent<KnightShieldRippleFader>();
        fader.Initialize(lr);
    }
}

/// <summary>
/// محوشدگی سریع حلقه امواج پرواز سپر در هوا
/// </summary>
public class KnightShieldRippleFader : MonoBehaviour
{
    private LineRenderer lr;
    private float lifeTime = 0.13f;
    private float timer = 0f;

    public void Initialize(LineRenderer renderer)
    {
        lr = renderer;
        timer = 0f;
        Destroy(gameObject, lifeTime + 0.02f);
    }

    private void Update()
    {
        if (lr == null) return;
        timer += Time.deltaTime;
        float prog = Mathf.Clamp01(timer / lifeTime);
        float r = Mathf.Lerp(0.2f, 0.58f, prog);
        float alpha = Mathf.Lerp(0.6f, 0f, prog);

        int count = lr.positionCount;
        Vector3 center = transform.position;
        for (int i = 0; i < count; i++)
        {
            float a = i * (Mathf.PI * 2f / count);
            Vector3 pt = center + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
            lr.SetPosition(i, pt);
        }

        Color c = new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, alpha);
        lr.startColor = c;
        lr.endColor = c;
        lr.startWidth = Mathf.Lerp(0.045f, 0.01f, prog);
        lr.endWidth = lr.startWidth;
    }
}

/// <summary>
/// کنترلر افکت انفجاری هلال صوتی و برش هوایی در دهانه پرتاب سپر
/// </summary>
public class KnightShieldThrowBurstController : MonoBehaviour
{
    private Vector2 throwDirection;
    private float duration = 0.25f;
    private float timer = 0f;

    private LineRenderer crescentArcOuter;
    private LineRenderer crescentArcInner;
    private List<LineRenderer> jetRibbons = new List<LineRenderer>();
    private const int RIBBON_COUNT = 4;
    private List<float> ribbonAngleOffsets = new List<float> { -32f, -14f, 14f, 32f };

    public void Initialize(Vector2 direction)
    {
        throwDirection = direction.normalized;
        timer = 0f;

        // ۱. هلال صوتی دو لایه (لایه بیرونی آبی دش + لایه داخلی سفید درخشان)
        crescentArcOuter = CreateArc("ArcOuter", 0.14f, 108);
        crescentArcInner = CreateArc("ArcInner", 0.07f, 109);

        // ۲. چهار خط پرفشار برش هوایی به سمت جلو
        for (int i = 0; i < RIBBON_COUNT; i++)
        {
            GameObject rObj = new GameObject($"JetRibbon_{i}");
            rObj.transform.SetParent(transform);
            rObj.transform.localPosition = Vector3.zero;

            LineRenderer lr = rObj.AddComponent<LineRenderer>();
            lr.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
            lr.useWorldSpace = true;
            lr.positionCount = 8;
            lr.startWidth = 0.08f;
            lr.endWidth = 0.01f;
            lr.sortingLayerName = "Layer 2";
            lr.sortingOrder = 107;

            jetRibbons.Add(lr);
        }

        Destroy(gameObject, duration + 0.04f);
    }

    private LineRenderer CreateArc(string name, float width, int order)
    {
        GameObject arcObj = new GameObject(name);
        arcObj.transform.SetParent(transform);
        arcObj.transform.localPosition = Vector3.zero;

        LineRenderer lr = arcObj.AddComponent<LineRenderer>();
        lr.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
        lr.useWorldSpace = true;
        lr.positionCount = 21;
        lr.startWidth = width;
        lr.endWidth = 0.01f;
        lr.sortingLayerName = "Layer 2";
        lr.sortingOrder = order;
        return lr;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float progress = Mathf.Clamp01(timer / duration);
        float easeOut = 1f - Mathf.Pow(1f - progress, 2.5f);
        float alpha = Mathf.Lerp(1f, 0f, progress);

        float baseAngle = Mathf.Atan2(throwDirection.y, throwDirection.x);
        Vector3 origin = transform.position + (Vector3)(throwDirection * (easeOut * 0.75f));

        // ۱. به‌روزرسانی هلال صوتی بیرونی
        UpdateCrescent(crescentArcOuter, origin, baseAngle, easeOut, 1.25f,
            new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, alpha),
            new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, 0f));

        // ۲. به‌روزرسانی هلال صوتی داخلی (تیغه سفید برش)
        UpdateCrescent(crescentArcInner, origin, baseAngle, easeOut, 0.95f,
            new Color(KnightShieldEffectsHelper.COLOR_CORE.r, KnightShieldEffectsHelper.COLOR_CORE.g, KnightShieldEffectsHelper.COLOR_CORE.b, alpha),
            new Color(KnightShieldEffectsHelper.COLOR_CORE.r, KnightShieldEffectsHelper.COLOR_CORE.g, KnightShieldEffectsHelper.COLOR_CORE.b, 0f));

        // ۳. به‌روزرسانی خطوط پرفشار برش هوایی
        for (int i = 0; i < jetRibbons.Count; i++)
        {
            if (jetRibbons[i] == null) continue;

            float ang = (baseAngle * Mathf.Rad2Deg + ribbonAngleOffsets[i]) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            float dist = Mathf.Lerp(0.2f, 1.5f, easeOut);
            int count = jetRibbons[i].positionCount;

            for (int p = 0; p < count; p++)
            {
                float prog = (float)p / (count - 1);
                Vector3 pt = transform.position + (Vector3)(dir * (dist * prog));
                jetRibbons[i].SetPosition(p, pt);
            }

            Color c = new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, alpha * 0.85f);
            jetRibbons[i].startColor = c;
            jetRibbons[i].endColor = new Color(c.r, c.g, c.b, 0f);
            jetRibbons[i].startWidth = Mathf.Lerp(0.08f, 0.015f, easeOut);
            jetRibbons[i].endWidth = 0.005f;
        }
    }

    private void UpdateCrescent(LineRenderer lr, Vector3 origin, float baseAngle, float easeOut, float maxRadius, Color startC, Color endC)
    {
        if (lr == null) return;
        int count = lr.positionCount;
        float arcSpan = 115f * Mathf.Deg2Rad;
        float arcRadius = Mathf.Lerp(0.25f, maxRadius, easeOut);

        for (int i = 0; i < count; i++)
        {
            float prog = (float)i / (count - 1);
            float a = baseAngle - (arcSpan * 0.5f) + (prog * arcSpan);
            float forwardOffset = Mathf.Cos((prog - 0.5f) * Mathf.PI) * 0.24f * arcRadius;
            Vector3 pt = origin + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * arcRadius + (Vector3)(throwDirection * forwardOffset);
            lr.SetPosition(i, pt);
        }

        lr.startColor = startC;
        lr.endColor = endC;
    }
}

/// <summary>
/// کنترلر بارقه‌های اصابت سپر به رنگ آبی دش شوالیه
/// </summary>
public class KnightShieldImpactController : MonoBehaviour
{
    private const int SPARK_COUNT = 6;
    private List<LineRenderer> sparkLines = new List<LineRenderer>();
    private List<Vector2> sparkDirs = new List<Vector2>();
    private LineRenderer impactRing;
    private float duration = 0.18f;
    private float timer = 0f;

    public void Initialize()
    {
        // ۱. حلقه موج شوک برخورد
        GameObject rObj = new GameObject("ImpactRing");
        rObj.transform.SetParent(transform);
        rObj.transform.localPosition = Vector3.zero;

        impactRing = rObj.AddComponent<LineRenderer>();
        impactRing.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
        impactRing.useWorldSpace = true;
        impactRing.loop = true;
        impactRing.positionCount = 18;
        impactRing.startWidth = 0.08f;
        impactRing.endWidth = 0.08f;
        impactRing.sortingLayerName = "Layer 2";
        impactRing.sortingOrder = 113;

        // ۲. بارقه‌های جهنده برخورد
        for (int i = 0; i < SPARK_COUNT; i++)
        {
            GameObject spObj = new GameObject($"Spark_{i}");
            spObj.transform.SetParent(transform);
            spObj.transform.localPosition = Vector3.zero;

            LineRenderer lr = spObj.AddComponent<LineRenderer>();
            lr.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
            lr.useWorldSpace = true;
            lr.positionCount = 2;
            lr.startWidth = 0.07f;
            lr.endWidth = 0.01f;
            lr.sortingLayerName = "Layer 2";
            lr.sortingOrder = 114;

            float angle = (i * (360f / SPARK_COUNT) + Random.Range(-20f, 20f)) * Mathf.Deg2Rad;
            sparkDirs.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
            sparkLines.Add(lr);
        }

        Destroy(gameObject, duration + 0.03f);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float progress = Mathf.Clamp01(timer / duration);
        float easeOut = 1f - Mathf.Pow(1f - progress, 2f);
        float alpha = Mathf.Lerp(1f, 0f, progress);

        Vector3 center = transform.position;

        // به‌روزرسانی حلقه ضربه
        if (impactRing != null)
        {
            float curR = Mathf.Lerp(0.15f, 0.65f, easeOut);
            int segs = impactRing.positionCount;
            for (int s = 0; s < segs; s++)
            {
                float a = s * (Mathf.PI * 2f / segs);
                Vector3 pt = center + new Vector3(Mathf.Cos(a) * curR, Mathf.Sin(a) * curR, 0f);
                impactRing.SetPosition(s, pt);
            }

            Color rc = new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, alpha * 0.9f);
            impactRing.startColor = KnightShieldEffectsHelper.COLOR_CORE;
            impactRing.endColor = rc;
            impactRing.startWidth = Mathf.Lerp(0.08f, 0.015f, progress);
            impactRing.endWidth = impactRing.startWidth;
        }

        // به‌روزرسانی بارقه‌ها
        for (int i = 0; i < sparkLines.Count; i++)
        {
            if (sparkLines[i] == null) continue;

            float startD = Mathf.Lerp(0.05f, 0.45f, easeOut);
            float endD = Mathf.Lerp(0.15f, 0.85f, easeOut);

            sparkLines[i].SetPosition(0, center + (Vector3)(sparkDirs[i] * startD));
            sparkLines[i].SetPosition(1, center + (Vector3)(sparkDirs[i] * endD));

            Color c = new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, alpha);
            sparkLines[i].startColor = KnightShieldEffectsHelper.COLOR_CORE;
            sparkLines[i].endColor = new Color(c.r, c.g, c.b, 0f);
        }
    }
}

/// <summary>
/// کنترلر حلقه پالس دریافت سپر توسط شوالیه
/// </summary>
public class KnightShieldCatchController : MonoBehaviour
{
    private LineRenderer ring;
    private float duration = 0.2f;
    private float timer = 0f;

    public void Initialize()
    {
        ring = gameObject.AddComponent<LineRenderer>();
        ring.material = KnightShieldEffectsHelper.GetSpriteDefaultMaterial();
        ring.useWorldSpace = true;
        ring.loop = true;
        ring.positionCount = 24;
        ring.startWidth = 0.1f;
        ring.endWidth = 0.1f;
        ring.sortingLayerName = "Layer 2";
        ring.sortingOrder = 115;

        Destroy(gameObject, duration + 0.03f);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float progress = Mathf.Clamp01(timer / duration);
        float easeOut = 1f - Mathf.Pow(1f - progress, 2f);
        float alpha = Mathf.Lerp(0.9f, 0f, progress);
        float curRadius = Mathf.Lerp(0.2f, 1.05f, easeOut);

        Vector3 center = transform.position;
        int segs = ring.positionCount;
        for (int i = 0; i < segs; i++)
        {
            float a = i * (Mathf.PI * 2f / segs);
            Vector3 pt = center + new Vector3(Mathf.Cos(a) * curRadius, Mathf.Sin(a) * curRadius, 0f);
            ring.SetPosition(i, pt);
        }

        Color c = new Color(KnightShieldEffectsHelper.COLOR_BLUE.r, KnightShieldEffectsHelper.COLOR_BLUE.g, KnightShieldEffectsHelper.COLOR_BLUE.b, alpha);
        ring.startColor = KnightShieldEffectsHelper.COLOR_CORE;
        ring.endColor = c;
        ring.startWidth = Mathf.Lerp(0.1f, 0.01f, progress);
        ring.endWidth = ring.startWidth;
    }
}
