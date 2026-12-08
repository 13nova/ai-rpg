using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcText;
    public TMP_InputField playerInput;
    public Button sendButton;
    public LLMManager llmManager;
    public Animator npcAnimator;

    [Header("Portrait Camera")]
    public GameObject portraitCamera; // Ссылка на нашу камеру

    private bool isProcessing = false;

    void Start()
    {
        // Прячем окно при старте
        dialoguePanel.SetActive(false);
        portraitCamera.SetActive(false); // Выключаем камеру при старте
        // Вешаем слушатель на кнопку
        sendButton.onClick.AddListener(OnSendClicked);
    }

    void Update()
    {
        // Открываем диалог по нажатию на клавишу 'E'
        if (Input.GetKeyDown(KeyCode.E) && !dialoguePanel.activeSelf)
        {
            OpenDialogue();
        }
        // Закрываем по нажатию 'Escape'
        else if (Input.GetKeyDown(KeyCode.Escape) && dialoguePanel.activeSelf)
        {
            CloseDialogue();
        }
    }

    public void OpenDialogue()
    {
        dialoguePanel.SetActive(true);
        portraitCamera.SetActive(true);
        Time.timeScale = 0f; // Ставим игру на паузу!
        npcText.text = "Кузнец смотрит на тебя с недоверием...";
        playerInput.Select();
    }

    public void CloseDialogue()
    {
        dialoguePanel.SetActive(false);
        portraitCamera.SetActive(false);
        Time.timeScale = 1f; // Снимаем паузу
    }

          void OnSendClicked()
    {
        if (isProcessing || string.IsNullOrWhiteSpace(playerInput.text)) return;

        isProcessing = true;
        string playerText = playerInput.text;
        playerInput.text = ""; 
        npcText.text = "Кузнец что-то бормочет...";

        if (npcAnimator != null) npcAnimator.SetBool("isTalking", true);
        
        StartCoroutine(llmManager.GetNPCResponse(playerText, (jsonResponse) => 
        {
            try
            {
                // 1. ЖЕСТКАЯ ОЧИСТКА ОТ КИТАЙСКОГО МУСОРА
                // Удаляем все символы, которые не являются русскими буквами, латиницей, цифрами или базовой пунктуацией
                string cleanedResponse = System.Text.RegularExpressions.Regex.Replace(jsonResponse, @"[^\u0400-\u04FFa-zA-Z0-9\s\{\}\[\]\"":,\.\?!\-']", "");

                // 2. Ищем границы JSON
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
                    else
                    {
                        npcText.text = "[Ошибка] Модель вернула пустой текст.";
                    }
                }
                else
                {
                    // Если JSON сломался, показываем то, что осталось после чистки
                    npcText.text = cleanedResponse;
                }
            }
            catch
            {
                npcText.text = "[Ошибка парсинга] " + jsonResponse;
            }
            
            if (npcAnimator != null) npcAnimator.SetBool("isTalking", false);
            
            isProcessing = false;
            playerInput.Select();
        }));
    }
}