using Unity.VisualScripting;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 1;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameSessionManager.Instance.AddCoin(coinValue);
            Destroy(gameObject);
        }
    }
}
