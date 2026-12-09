using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcText;
    public TMP_InputField playerInput;
    public Button sendButton;
    public LLMManager llmManager;
    
    [Header("3D Setup")]
    public GameObject portraitCamera;
    public Animator npcAnimator;    // Аниматор кузнеца
    public Animator playerAnimator; // <--- ВОТ ОНА! Аниматор игрока

    private bool isProcessing = false;

    void Start()
    {
        dialoguePanel.SetActive(false);
        portraitCamera.SetActive(false);
        sendButton.onClick.AddListener(OnSendClicked);
    }

    void Update()
    {
        // Если нажали E, и панель закрыта - открываем
        if (Input.GetKeyDown(KeyCode.E) && !dialoguePanel.activeSelf)
        {
            OpenDialogue();
        }
        // Если нажали Escape, и панель открыта - закрываем
        else if (Input.GetKeyDown(KeyCode.Escape) && dialoguePanel.activeSelf)
        {
            CloseDialogue();
        }
    }

    public void OpenDialogue()
    {
        dialoguePanel.SetActive(true);
        portraitCamera.SetActive(true);
        Time.timeScale = 0f; // Пауза
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        npcText.text = "Кузнец смотрит на тебя с недоверием...";
        
        // Кузнец молчит, игрок молчит
        if (npcAnimator != null) npcAnimator.SetBool("isTalking", false);
        if (playerAnimator != null) playerAnimator.SetBool("isTalking", false);
        
        playerInput.Select();
    }

    public void CloseDialogue()
    {
        dialoguePanel.SetActive(false);
        portraitCamera.SetActive(false);
        Time.timeScale = 1f; // Снимаем паузу

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Выключаем анимации
        if (npcAnimator != null) npcAnimator.SetBool("isTalking", false);
        if (playerAnimator != null) playerAnimator.SetBool("isTalking", false);
    }

    void OnSendClicked()
    {
        if (isProcessing || string.IsNullOrWhiteSpace(playerInput.text)) return;

        isProcessing = true;
        string playerText = playerInput.text;
        playerInput.text = ""; 
        npcText.text = "Кузнец что-то бормочет...";

        // Включаем анимацию разговора кузнецу И игроку
        if (npcAnimator != null) npcAnimator.SetBool("isTalking", true);
        if (playerAnimator != null) playerAnimator.SetBool("isTalking", true);
        
        StartCoroutine(llmManager.GetNPCResponse(playerText, (jsonResponse) => 
        {
            try
            {
                string cleanedResponse = System.Text.RegularExpressions.Regex.Replace(jsonResponse, @"[^\u0400-\u04FFa-zA-Z0-9\s\{\}\[\]\"":,\.\?!\-']", "");
                int startIndex = cleanedResponse.IndexOf('{');
                int endIndex = cleanedResponse.LastIndexOf('}');

                if (startIndex >= 0 && endIndex > startIndex)
                {
                    string cleanJson = cleanedResponse.Substring(startIndex, endIndex - startIndex + 1);
                    NPCData data = JsonUtility.FromJson<NPCData>(cleanJson);
                    
                    if (data != null && !string.IsNullOrEmpty(data.text))
                    {
                        npcText.text = data.text;
                    }
                }
                else
                {
                    npcText.text = cleanedResponse;
                }
            }
            catch
            {
                npcText.text = "[Ошибка парсинга] " + jsonResponse;
            }
            
            // Выключаем анимации после ответа
            if (npcAnimator != null) npcAnimator.SetBool("isTalking", false);
            if (playerAnimator != null) playerAnimator.SetBool("isTalking", false);
            
            isProcessing = false;
            playerInput.Select();
        }));
    }
}