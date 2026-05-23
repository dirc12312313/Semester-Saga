using UnityEngine;
using Cinemachine;
using System.Collections;

public class MapTransition : MonoBehaviour
{
    [SerializeField] private PolygonCollider2D mapBoundary;
    [SerializeField] private Transform destinationWaypoint;
    [SerializeField] private float reenableDelay = 0.3f;
    private CinemachineConfiner confiner;
    private CinemachineVirtualCamera vcam;
    private static bool canTransition = true;

    private void Awake()
    {
        confiner = FindFirstObjectByType<CinemachineConfiner>();
        vcam = FindFirstObjectByType<CinemachineVirtualCamera>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canTransition || !other.CompareTag("Player")) return;
        StartCoroutine(DoTransition(other));
    }

    private IEnumerator DoTransition(Collider2D player)
    {
        canTransition = false;
        var controller = player.GetComponent<PlayerController>();

        
        confiner.enabled = false;
        vcam.PreviousStateIsValid = false;

        yield return null;

        
        player.transform.position = destinationWaypoint.position;
        controller?.StopMovement(0.25f);

        
        Vector3 camPos = new Vector3(
            player.transform.position.x,
            player.transform.position.y,
            player.transform.position.z - 10f 
        );
        vcam.ForceCameraPosition(camPos, Quaternion.identity);
        vcam.PreviousStateIsValid = false;
        vcam.Follow = player.transform; 

        yield return null;

        
        confiner.m_BoundingShape2D = mapBoundary;
        confiner.InvalidatePathCache();
        confiner.enabled = true;

        
        vcam.Follow = player.transform;

        yield return new WaitForSeconds(reenableDelay);
        canTransition = true;
    }
}
