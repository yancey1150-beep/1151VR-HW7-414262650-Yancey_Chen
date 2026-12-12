using UnityEngine;

/// <summary>
/// Fits a RectTransform to <see cref="Screen.safeArea"/> at runtime so HUD elements
/// stay clear of the Dynamic Island, rounded corners, and home indicator on iPhone displays.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    [Header("Editor Game View Fallback")]
    [Tooltip("Applies conservative landscape insets in the Editor only when Screen.safeArea covers 100% of a wide (>= 2:1) Game View. Real devices and Device Simulator always use Screen.safeArea.")]
    [SerializeField] private bool simulateLandscapeInsetsInEditor = true;
    [SerializeField] private Vector2 fallbackReferencePoints = new Vector2(874f, 402f);
    [SerializeField, Min(0f)] private float fallbackHorizontalInsetPt = 62f;
    [SerializeField, Min(0f)] private float fallbackTopInsetPt = 0f;
    [SerializeField, Min(0f)] private float fallbackBottomInsetPt = 21f;

    private RectTransform rectTransform;
    private Rect lastAppliedSafeArea;
    private Vector2Int lastScreenSize;
    private ScreenOrientation lastOrientation;
    private bool lastSimulateFlag;

    private void OnEnable()
    {
        rectTransform = GetComponent<RectTransform>();
        ApplySafeArea(force: true);
    }

    private void OnRectTransformDimensionsChange()
    {
        if (isActiveAndEnabled)
        {
            ApplySafeArea(force: false);
        }
    }

    private void Update()
    {
        ApplySafeArea(force: false);
    }

    public void ApplySafeArea(bool force = false)
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        int screenWidth = Screen.width;
        int screenHeight = Screen.height;
        if (screenWidth <= 0 || screenHeight <= 0)
        {
            return;
        }

        Rect safeArea = ResolveSafeArea(screenWidth, screenHeight);
        Vector2Int currentSize = new Vector2Int(screenWidth, screenHeight);
        ScreenOrientation currentOrientation = Screen.orientation;

        if (!force
            && safeArea == lastAppliedSafeArea
            && currentSize == lastScreenSize
            && currentOrientation == lastOrientation
            && simulateLandscapeInsetsInEditor == lastSimulateFlag)
        {
            return;
        }

        lastAppliedSafeArea = safeArea;
        lastScreenSize = currentSize;
        lastOrientation = currentOrientation;
        lastSimulateFlag = simulateLandscapeInsetsInEditor;

        Vector2 anchorMin = new Vector2(
            Mathf.Clamp01(safeArea.xMin / screenWidth),
            Mathf.Clamp01(safeArea.yMin / screenHeight)
        );
        Vector2 anchorMax = new Vector2(
            Mathf.Clamp01(safeArea.xMax / screenWidth),
            Mathf.Clamp01(safeArea.yMax / screenHeight)
        );

        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    private Rect ResolveSafeArea(int screenWidth, int screenHeight)
    {
        Rect safeArea = Screen.safeArea;

#if UNITY_EDITOR
        bool isFullScreenSafeArea =
            Mathf.Approximately(safeArea.x, 0f)
            && Mathf.Approximately(safeArea.y, 0f)
            && Mathf.Approximately(safeArea.width, screenWidth)
            && Mathf.Approximately(safeArea.height, screenHeight);

        bool isUltraWideLandscape = screenWidth > screenHeight && ((float)screenWidth / screenHeight) >= 2.0f;

        if (simulateLandscapeInsetsInEditor && isFullScreenSafeArea && isUltraWideLandscape)
        {
            float refWidth = Mathf.Max(1f, fallbackReferencePoints.x);
            float refHeight = Mathf.Max(1f, fallbackReferencePoints.y);

            float horizontalPx = screenWidth * (fallbackHorizontalInsetPt / refWidth);
            float topPx = screenHeight * (fallbackTopInsetPt / refHeight);
            float bottomPx = screenHeight * (fallbackBottomInsetPt / refHeight);

            float width = Mathf.Max(1f, screenWidth - horizontalPx * 2f);
            float height = Mathf.Max(1f, screenHeight - topPx - bottomPx);
            return new Rect(horizontalPx, bottomPx, width, height);
        }
#endif

        return safeArea;
    }
}
