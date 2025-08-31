using UnityEngine;

public class EnviromentSpawnerl : MonoBehaviour
{
    [Tooltip("the prefab of your entire environment segment")]
    public GameObject environmentPrefab;
    public bool hasSpawned = false;
    void OnTriggerEnter(Collider other)
    {
        if (hasSpawned) return;
        if (!other.CompareTag("Player")) return;

        var segment = GetComponentInParent<EnviromentSegment>();
        if (segment == null || segment.swapPoint == null)
        {
            Debug.LogError("No EnviromentSegment found in parent hierarchy.");
            return;
        }
        
        Instantiate(
            environmentPrefab,
            segment.swapPoint.position,
            segment.swapPoint.rotation
        );
        hasSpawned = true; // Ensure it only spawns once

    }

}

// using UnityEngine;

// public class EnviromentSpawnerl : MonoBehaviour
// {
//     [Tooltip("The prefab of your entire environment segment")]
//     public GameObject environmentPrefab;
//     private bool hasSpawned = false;

//     private void OnTriggerEnter(Collider other)
//     {
//         if (hasSpawned) return;
//         if (!other.CompareTag("Player")) return;

//         var segment = GetComponentInParent<EnviromentSegment>();
//         if (segment == null || segment.swapPoint == null)
//         {
//             Debug.LogError("No EnviromentSegment found in parent hierarchy.");
//             return;
//         }

//         Instantiate(
//             environmentPrefab,
//             segment.swapPoint.position,
//             segment.swapPoint.rotation
//         );

//         hasSpawned = true; // Ensure it only spawns once
//     }
// }
