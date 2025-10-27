using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class NPCChatUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_InputField InputField;    
    public TextMeshProUGUI ResponseText;  
    public GameObject Panel;       

    [Header("Settings")]
    public string serverUrl = "http://127.0.0.1:8000/chat";

    public FirstPersonController playerController; 

    private Coroutine thinkingCoroutine;

    void Start()
    {
        if (Panel != null)
            Panel.SetActive(false);

      
        playerController = FindObjectOfType<FirstPersonController>();
    }

    public void OpenChat()
    {
        if (Panel != null)
            Panel.SetActive(true);

        if (playerController != null)
        {
            playerController.canMove = false;
            playerController.LockCursor(false);
        }

        if (InputField != null)
            InputField.ActivateInputField();

        StartCoroutine(GetGreeting());
    }

    IEnumerator GetGreeting()
    {
        using (UnityWebRequest request = UnityWebRequest.PostWwwForm("http://127.0.0.1:8000/greet", ""))
        {
            request.downloadHandler = new DownloadHandlerBuffer();
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ResponseData response = JsonUtility.FromJson<ResponseData>(request.downloadHandler.text);
                if (ResponseText != null)
                    ResponseText.text = response.response;
            }
            else
            {
                if (ResponseText != null)
                    ResponseText.text = "Error: " + request.error;
            }
        }
    }

    public void OnSendButton()
    {
        string message = InputField.text;

        if (!string.IsNullOrEmpty(message))
        {
    
            if (thinkingCoroutine != null)
                StopCoroutine(thinkingCoroutine);
            thinkingCoroutine = StartCoroutine(ShowThinking());

            StartCoroutine(SendMessageToServer(message));
            InputField.text = "";
            InputField.ActivateInputField();
        }
    }

    public void OnCloseButton()
    {
        if (Panel != null)
            Panel.SetActive(false);

        if (playerController != null)
        {
            playerController.canMove = true;
            playerController.LockCursor(true);
        }
    }

    IEnumerator SendMessageToServer(string userMessage)
    {
    
        string json = "{\"prompt\":\"" + userMessage + "\"}";

        using (UnityWebRequest request = new UnityWebRequest(serverUrl, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

 
            if (thinkingCoroutine != null)
                StopCoroutine(thinkingCoroutine);

            if (request.result == UnityWebRequest.Result.Success)
            {
                string responseJson = request.downloadHandler.text;

  
                ResponseData response = JsonUtility.FromJson<ResponseData>(responseJson);

                if (ResponseText != null)
                    ResponseText.text = response.response;
            }
            else
            {
                if (ResponseText != null)
                    ResponseText.text = "Error: " + request.error;
            }
        }
    }


    IEnumerator ShowThinking()
    {
        string baseText = "Marlon is thinking";
        int dots = 0;

        while (true)
        {
            ResponseText.text = baseText + new string('.', dots);
            dots = (dots + 1) % 4;
            yield return new WaitForSeconds(0.5f);
        }
    }


    [System.Serializable]
    public class ResponseData
    {
        public string response;
    }
}
