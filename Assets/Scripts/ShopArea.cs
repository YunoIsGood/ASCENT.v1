using UnityEngine;
using UnityEngine.UI;

public class ShopArea : MonoBehaviour
{
    [Header("UI 설정")]
    public GameObject uiButtonPrefab; 
    public Vector3 headOffset = new Vector3(0f, 1.5f, 0f);

    public ShopItemData[] myItems;
    private bool isItemsGenerated = false;

    private GameObject spawnedButton;
    private RectTransform buttonRect;
    private Canvas mainCanvas;
    private Camera mainCamera;
    
    private bool isPlayerNear = false;

    private void Start()
    {
        mainCamera = Camera.main;

        GameObject canvasObject = GameObject.FindGameObjectWithTag("MainCanvas");
        mainCanvas = canvasObject != null ? canvasObject.GetComponent<Canvas>() : null;

        if (mainCanvas != null && uiButtonPrefab != null)
        {
            spawnedButton = Instantiate(uiButtonPrefab, mainCanvas.transform);
            buttonRect = spawnedButton.GetComponent<RectTransform>();

            Button btn = spawnedButton.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() => 
                {
                    if (isPlayerNear && ShopUIManager.Instance != null && !ShopUIManager.Instance.shopPanel.activeSelf)
                    {
                        if (!isItemsGenerated) GenerateMyItems(); 

                        ShopUIManager.Instance.OpenShop(this); 
                        spawnedButton.SetActive(false); 
                    }
                });
            }

            spawnedButton.SetActive(false); 
        }
    }

    private void Update()
    {
        if (spawnedButton != null && spawnedButton.activeSelf)
        {
            UpdateButtonPosition();
        }

        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (ShopUIManager.Instance != null)
            {
                if (!ShopUIManager.Instance.shopPanel.activeSelf)
                {
                    if (!isItemsGenerated) GenerateMyItems(); 

                    ShopUIManager.Instance.OpenShop(this);
                    if (spawnedButton != null) spawnedButton.SetActive(false);
                }
                else
                {
                    ShopUIManager.Instance.CloseShop();
                    if (spawnedButton != null) spawnedButton.SetActive(true);
                }
            }
        }
    }

    private void GenerateMyItems()
    {
        if (ShopUIManager.Instance == null) return;

        int slotCount = ShopUIManager.Instance.shopSlots.Length;
        myItems = new ShopItemData[slotCount];
        
        for (int i = 0; i < slotCount; i++)
        {
            myItems[i] = ShopUIManager.Instance.GetRandomItemByWeight(); 
        }
        isItemsGenerated = true;
    }

    private void UpdateButtonPosition()
    {
        Vector3 screenPos = mainCamera.WorldToScreenPoint(transform.position + headOffset);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            mainCanvas.GetComponent<RectTransform>(), 
            screenPos, 
            mainCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : mainCanvas.worldCamera, 
            out Vector2 localPos);

        buttonRect.localPosition = localPos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (spawnedButton != null) 
                spawnedButton.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            if (spawnedButton != null) 
                spawnedButton.SetActive(false);

            if (ShopUIManager.Instance != null && ShopUIManager.Instance.shopPanel.activeSelf)
            {
                ShopUIManager.Instance.CloseShop();
            }
        }
    }

    private void OnDisable()
    {
        isPlayerNear = false;
        if (spawnedButton != null)
        {
            spawnedButton.SetActive(false);
        }

        isItemsGenerated = false; 
        myItems = null;           
    }

    private void OnDestroy()
    {
        if (spawnedButton != null)
        {
            Destroy(spawnedButton);
        }
    }
}