using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 발사 때마다 총구에서 탄착점 쪽으로 짧은 빛줄기가 날아가다 사라지게 한다.
/// 보여주기만 하며, 실제 탄 판정에는 관여하지 않는다.
/// LineRenderer를 풀링해서 재사용한다.
/// </summary>
public class BulletTracer : MonoBehaviour
{
    [Header("Source")]
    [Tooltip("트레이서가 출발할 총구 위치(빈 오브젝트를 총구 끝에 둔다)")]
    [SerializeField] private Transform muzzle;

    [Header("Look")]
    [Tooltip("비워 두면 Sprites/Default 셰이더로 임시 머티리얼을 만든다")]
    [SerializeField] private Material material;
    [SerializeField] private Color color = new Color(1f, 0.85f, 0.4f, 1f);
    [SerializeField, Min(0.001f)] private float width = 0.03f;

    [Header("Motion")]
    [Tooltip("트레이서가 눈에 보이는 이동 속도(m/s). 실제 탄속과는 별개")]
    [SerializeField, Min(1f)] private float tracerSpeed = 400f;
    [SerializeField, Min(0.1f)] private float tracerLength = 6f;
    [Tooltip("빗나간 탄도 이 거리까지만 그린다")]
    [SerializeField, Min(1f)] private float maxVisualDistance = 150f;

    private class Tracer
    {
        public LineRenderer Line;
        public Vector3 Start;
        public Vector3 Direction;
        public float TotalDistance;
        public float Travelled;
        public bool Active;
    }

    private readonly List<Tracer> pool = new List<Tracer>();
    private IShotSource shotSource;
    private Transform container;
    private Material runtimeMaterial;
    private Gradient fadeGradient;

    private void Awake()
    {
        shotSource = GetComponent<IShotSource>();

        if (shotSource == null)
            Debug.LogError($"{nameof(BulletTracer)}: 같은 오브젝트에 IShotSource(Gun)가 필요합니다.", this);
        if (muzzle == null)
            Debug.LogError($"{nameof(BulletTracer)}: muzzle이 비어 있습니다.", this);

        container = new GameObject("Tracers").transform;

        if (material == null)
        {
            runtimeMaterial = new Material(Shader.Find("Sprites/Default"));
            material = runtimeMaterial;
        }

        // 꼬리는 투명, 머리는 불투명하게
        fadeGradient = new Gradient();
        fadeGradient.SetKeys(
            new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(color.a, 1f) });
    }

    private void OnEnable()
    {
        if (shotSource != null) shotSource.ShotFired += OnShotFired;
    }

    private void OnDisable()
    {
        if (shotSource != null) shotSource.ShotFired -= OnShotFired;
    }

    private void OnDestroy()
    {
        if (container != null) Destroy(container.gameObject);
        if (runtimeMaterial != null) Destroy(runtimeMaterial);
    }

    private void OnShotFired(BallisticResult result)
    {
        if (muzzle == null) return;

        Vector3 start = muzzle.position;
        Vector3 toEnd = result.EndPoint - start;
        float distance = toEnd.magnitude;
        if (distance < 0.01f) return;

        Tracer tracer = GetFreeTracer();
        tracer.Start = start;
        tracer.Direction = toEnd / distance;
        tracer.TotalDistance = Mathf.Min(distance, maxVisualDistance);
        tracer.Travelled = 0f;
        tracer.Active = true;
        tracer.Line.enabled = true;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        for (int i = 0; i < pool.Count; i++)
        {
            Tracer t = pool[i];
            if (!t.Active) continue;

            t.Travelled += tracerSpeed * dt;

            float head = Mathf.Min(t.Travelled, t.TotalDistance);
            float tail = Mathf.Max(0f, t.Travelled - tracerLength);

            if (tail >= t.TotalDistance)
            {
                t.Active = false;
                t.Line.enabled = false;
                continue;
            }

            t.Line.SetPosition(0, t.Start + t.Direction * tail);
            t.Line.SetPosition(1, t.Start + t.Direction * head);
        }
    }

    private Tracer GetFreeTracer()
    {
        for (int i = 0; i < pool.Count; i++)
            if (!pool[i].Active) return pool[i];

        var line = new GameObject("Tracer").AddComponent<LineRenderer>();
        line.transform.SetParent(container, false);
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.startWidth = width;
        line.endWidth = width;
        line.material = material;
        line.colorGradient = fadeGradient;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        line.enabled = false;

        var tracer = new Tracer { Line = line };
        pool.Add(tracer);
        return tracer;
    }
}