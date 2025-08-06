using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private Transform targetPortal;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.localPosition = targetPortal.position;
            MissionController.Instance.StartMission();
        }
    }
}
