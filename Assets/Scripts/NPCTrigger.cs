using UnityEngine;

public class NPCTrigger : MonoBehaviour
{
    public NPCChatUI chatUI;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            chatUI.OpenChat();
        }
    }
}
