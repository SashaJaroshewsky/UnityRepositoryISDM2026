using UnityEngine;

public class TriggerObject : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter method called with " + other.gameObject.name);
    }
    
    private void OnTriggerExit(Collider other)
    {
        Debug.Log("OnTriggerExit method called with " + other.gameObject.name);
    }
        
    private void OnTriggerStay(Collider other)
    {
        Debug.Log("OnTriggerStay method called with " + other.gameObject.name);
    }
}
