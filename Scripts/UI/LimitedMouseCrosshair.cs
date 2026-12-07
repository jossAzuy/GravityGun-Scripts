/*
 * LimitedMouseCrosshair
 * Replaces the system cursor with a UI crosshair that stays inside the screen margins,
 * and lets the crosshair click UI buttons. Esc frees the cursor; any other key hides it again.
 * Usage: add it to an object inside the Canvas, assign the crosshair RectTransform,
 * the Canvas' GraphicRaycaster and the scene's EventSystem.
 */
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LimitedMouseCrosshair : MonoBehaviour
{
    public RectTransform crosshair;

    private float leftLimit;
    private float rightLimit;
    private float topLimit;
    private float bottomLimit;

    [Header("Margins")]
    public float marginX = 10f;
    public float marginY = 10f;

    private Canvas canvas;

    [Header("UI Raycast")]
    public GraphicRaycaster raycaster;
    public EventSystem eventSystem;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;

        canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            RectTransform canvasRect = canvas.GetComponent<RectTransform>();

            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                leftLimit = marginX;
                rightLimit = canvasRect.rect.width - marginX;
                bottomLimit = marginY;
                topLimit = canvasRect.rect.height - marginY;
            }
        }
    }

    void Update()
    {
        if (crosshair == null || canvas == null)
            return;

        // Esc frees and shows the system cursor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        // Any other key confines and hides it again
        if (Input.anyKeyDown && !Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = false;
        }

        Vector3 mousePos = Input.mousePosition;

        if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
        {
            Camera cam = canvas.worldCamera;
            RectTransform canvasRect = canvas.GetComponent<RectTransform>();

            if (cam == null || canvasRect == null)
                return;

            // Convert the mouse position to canvas space and clamp it inside the margins
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, mousePos, cam, out Vector2 localPoint);
            localPoint.x = Mathf.Clamp(localPoint.x, canvasRect.rect.xMin + marginX, canvasRect.rect.xMax - marginX);
            localPoint.y = Mathf.Clamp(localPoint.y, canvasRect.rect.yMin + marginY, canvasRect.rect.yMax - marginY);

            crosshair.localPosition = localPoint;
        }
        else if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            mousePos.x = Mathf.Clamp(mousePos.x, leftLimit, rightLimit);
            mousePos.y = Mathf.Clamp(mousePos.y, bottomLimit, topLimit);

            crosshair.position = mousePos;
        }

        // Click UI buttons at the crosshair's position (the real cursor may be elsewhere)
        if (Input.GetMouseButtonDown(0) && raycaster != null && eventSystem != null)
        {
            PointerEventData pointerData = new PointerEventData(eventSystem);
            pointerData.position = crosshair.position;

            var results = new System.Collections.Generic.List<RaycastResult>();
            raycaster.Raycast(pointerData, results);

            foreach (RaycastResult result in results)
            {
                var button = result.gameObject.GetComponent<Button>();
                if (button != null)
                {
                    button.onClick.Invoke();
                    break; // Only the first button found
                }
            }
        }
    }
}
