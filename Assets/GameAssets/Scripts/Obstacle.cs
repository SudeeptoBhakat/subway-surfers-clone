using UnityEngine;

public class Obstacle : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            RunnerPlayerController controller = other.GetComponent<RunnerPlayerController>();
            if (controller != null)
            {
                controller.enabled = false;
            }

            GameSessionManager.Instance.Invoke("TriggerGameOver", 0.7f);
        }
    }
}
