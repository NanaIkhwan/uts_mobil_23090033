using UnityEngine;
using UnityEngine.UI;
using TMPro;                // hapus ini jika pakai Text biasa, ganti TMP_Text → Text

/// <summary>
/// Speedometer UI Controller
/// ──────────────────────────────────────────────────────────────
/// Hierarchy yang dibutuhkan:
///   Canvas
///    └── Speedometer
///         ├── Background   (Image)
///         ├── Needle       (Image — pivot di bawah tengah jarum)
///         └── SpeedText    (TextMeshPro atau Text)
///
/// Cara pakai:
///   1. Attach script ini ke GameObject "Speedometer"
///   2. Drag referensi di Inspector
///   3. Set MinAngle & MaxAngle sesuai desain jarum .png kamu
/// </summary>
public class SpeedometerUI : MonoBehaviour
{
    // ── REFERENCES ────────────────────────────────────────────────
    [Header("References")]
    [Tooltip("Drag komponen Image dari child 'Needle' ke sini.")]
    public RectTransform needle;

    [Tooltip("Drag komponen TMP_Text / Text dari child 'SpeedText' ke sini.")]
    public TMP_Text speedText;          // ganti TMP_Text → Text jika tidak pakai TMPro

    [Tooltip("Rigidbody mobil sebagai sumber kecepatan.")]
    public Rigidbody carRigidbody;

    // ── KECEPATAN ─────────────────────────────────────────────────
    [Header("Speed Settings")]
    [Tooltip("Kecepatan maksimum yang ditampilkan di speedometer (km/h).")]
    public float maxSpeed = 220f;

    [Tooltip("Tampilkan dalam km/h atau mph?")]
    public bool useMPH = false;

    // ── ROTASI JARUM ──────────────────────────────────────────────
    [Header("Needle Rotation")]
    [Tooltip("Rotasi Z jarum saat kecepatan = 0.\n" +
             "Contoh: jika jarum menunjuk kiri bawah saat 0 → isi -135")]
    public float minAngle = -135f;

    [Tooltip("Rotasi Z jarum saat kecepatan = maxSpeed.\n" +
             "Contoh: jika jarum menunjuk kanan bawah saat max → isi 135")]
    public float maxAngle = 135f;

    [Tooltip("Seberapa smooth jarum bergerak. Lebih besar = lebih cepat.")]
    [Range(1f, 20f)]
    public float needleSmoothSpeed = 8f;

    // ── FORMAT TEKS ───────────────────────────────────────────────
    [Header("Text Format")]
    [Tooltip("Format angka. {0} = angka kecepatan, {1} = satuan (km/h / mph)")]
    public string textFormat = "{0}";

    [Tooltip("Tampilkan satuan di teks? (km/h atau mph)")]
    public bool showUnit = false;

    // ── PRIVATE ───────────────────────────────────────────────────
    float _currentAngle;
    float _displaySpeed;        // kecepatan yang ditampilkan (sudah di-smooth)

    // ─────────────────────────────────────────────────────────────
    void Start()
    {
        if (needle == null)
            Debug.LogError("[Speedometer] Needle belum di-assign di Inspector!");
        if (speedText == null)
            Debug.LogWarning("[Speedometer] SpeedText belum di-assign, teks tidak akan update.");
        if (carRigidbody == null)
            Debug.LogError("[Speedometer] CarRigidbody belum di-assign di Inspector!");

        // Inisialisasi jarum di posisi 0
        _currentAngle = minAngle;
        if (needle != null)
            needle.localRotation = Quaternion.Euler(0f, 0f, minAngle);
    }

    void Update()
    {
        if (carRigidbody == null) return;

        // ── 1. HITUNG KECEPATAN ───────────────────────────────────
        // velocity.magnitude = m/s → konversi ke km/h atau mph
        float speedMS  = carRigidbody.linearVelocity.magnitude;
        float speedUnit = useMPH
                        ? speedMS * 2.23694f    // m/s → mph
                        : speedMS * 3.6f;       // m/s → km/h

        // ── 2. SMOOTH DISPLAY SPEED ───────────────────────────────
        // Smooth angka yang ditampilkan agar tidak loncat-loncat
        _displaySpeed = Mathf.Lerp(_displaySpeed, speedUnit, needleSmoothSpeed * Time.deltaTime);

        // ── 3. ROTASI JARUM ───────────────────────────────────────
        float speedRatio   = Mathf.Clamp01(_displaySpeed / maxSpeed);
        float targetAngle  = Mathf.Lerp(minAngle, maxAngle, speedRatio);

        _currentAngle = Mathf.Lerp(_currentAngle, targetAngle, needleSmoothSpeed * Time.deltaTime);

        if (needle != null)
            needle.localRotation = Quaternion.Euler(0f, 0f, _currentAngle);

        // ── 4. UPDATE TEKS ────────────────────────────────────────
        if (speedText != null)
        {
            int speedInt = Mathf.RoundToInt(_displaySpeed);
            if (showUnit)
            {
                string unit = useMPH ? "mph" : "km/h";
                speedText.text = string.Format(textFormat, speedInt, unit);
            }
            else
            {
                speedText.text = string.Format(textFormat, speedInt);
            }
        }
    }

#if UNITY_EDITOR
    // Preview jarum di Scene view saat edit mode
    void OnValidate()
    {
        if (needle != null)
            needle.localRotation = Quaternion.Euler(0f, 0f, minAngle);
    }
#endif
}