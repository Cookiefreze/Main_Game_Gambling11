using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class DragDropPlacement2D : MonoBehaviour
{
    [Header("Placement Settings")]
    [SerializeField] private LayerMask validDropLayers = ~0;
    [SerializeField] private LayerMask blockedLayers = 0;
    [SerializeField] private float checkRadius = 0.25f;
    [SerializeField] private bool snapToGrid = false;
    [SerializeField] private float gridSize = 1f;

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Color draggingColor = new Color(1f, 1f, 1f, 0.75f);
    [SerializeField] private Color invalidColor = new Color(1f, 0.35f, 0.35f, 0.75f);

    private Camera mainCam;
    private Collider2D selfCollider;
    private Color originalColor;
    private Vector3 startPosition;
    private bool isDragging;
    private bool isPlaced;

    private void Awake()
    {
        mainCam = Camera.main;
        selfCollider = GetComponent<Collider2D>();
        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        if (targetRenderer != null)
        {
            originalColor = targetRenderer.color;
        }
    }

    private void Update()
    {
        if (isPlaced || Mouse.current == null) return;

        Vector2 pointerWorldPos = GetPointerWorldPosition();

        if (Mouse.current.leftButton.wasPressedThisFrame && !isDragging)
        {
            if (IsPointerOverSelf(pointerWorldPos))
            {
                BeginDrag();
            }
        }

        if (isDragging)
        {
            Vector3 targetPos = snapToGrid ? SnapPosition(pointerWorldPos) : pointerWorldPos;
            targetPos.z = transform.position.z;
            Vector3 minBounds = mainCam.ViewportToWorldPoint(new Vector3(0.05f, 0.05f, 0f));
            Vector3 maxBounds = mainCam.ViewportToWorldPoint(new Vector3(0.95f, 0.95f, 0f));
            targetPos.x = Mathf.Clamp(targetPos.x, minBounds.x, maxBounds.x);
            targetPos.y = Mathf.Clamp(targetPos.y, minBounds.y, maxBounds.y);
            transform.position = targetPos;

            UpdateHoverTint(targetPos);

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                EndDrag(targetPos);
            }
        }
    }

    private void BeginDrag()
    {
        isDragging = true;
        startPosition = transform.position;
        UpdateHoverTint(transform.position);

        if (targetRenderer != null)
        {
            targetRenderer.color = draggingColor;
        }
    }

    private void EndDrag(Vector3 dropPos)
    {
        isDragging = false;

        if (CanPlaceAt(dropPos))
        {
            transform.position = dropPos;
            isPlaced = true;

            if (targetRenderer != null)
            {
                targetRenderer.color = originalColor;
            }

            OnPlaced(dropPos);
        }
        else
        {
            transform.position = startPosition;

            if (targetRenderer != null)
            {
                targetRenderer.color = originalColor;
            }
        }
    }

    private bool CanPlaceAt(Vector2 position)
    {
       
        bool wasEnabled = selfCollider.enabled;
        selfCollider.enabled = false;

        bool hitsBlocked = blockedLayers.value != 0 &&
            Physics2D.OverlapCircle(position, checkRadius, blockedLayers) != null;

        bool hitsValidSurface = validDropLayers.value == ~0 ||
            Physics2D.OverlapCircle(position, checkRadius, validDropLayers) != null;

        selfCollider.enabled = wasEnabled;

        return !hitsBlocked && hitsValidSurface;
    }

    private void UpdateHoverTint(Vector2 position)
    {
        if (targetRenderer == null) return;

        if (CanPlaceAt(position))
        {
            targetRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.75f);
        }
        else
        {
            targetRenderer.color = invalidColor;
        }
    }

    private Vector2 GetPointerWorldPosition()
    {
        if (mainCam == null) mainCam = Camera.main;
        Vector2 screenPos = Mouse.current.position.ReadValue();
        float depth = Mathf.Abs(mainCam.transform.position.z - transform.position.z);
        Vector3 world = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        return new Vector2(world.x, world.y);
    }

    private bool IsPointerOverSelf(Vector2 worldPos)
    {
        return selfCollider.OverlapPoint(worldPos);
    }

    private Vector3 SnapPosition(Vector2 rawPos)
    {
        float x = Mathf.Round(rawPos.x / gridSize) * gridSize;
        float y = Mathf.Round(rawPos.y / gridSize) * gridSize;
        return new Vector3(x, y, transform.position.z);
    }

    protected virtual void OnPlaced(Vector3 finalPosition)
    {
        
    }
}