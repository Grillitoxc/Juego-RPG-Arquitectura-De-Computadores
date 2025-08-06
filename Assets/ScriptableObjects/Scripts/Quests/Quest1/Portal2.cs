using UnityEngine;

public class Portal2 : MonoBehaviour
{
    [SerializeField] private Transform targetPortal;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.localPosition = targetPortal.position;
            MemoryMissionController.Instance.StartMission();
        }
    }
}