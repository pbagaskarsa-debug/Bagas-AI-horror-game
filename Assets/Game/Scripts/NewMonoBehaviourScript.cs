using UnityEngine;

public class TestBoolReceiver : MonoBehaviour
{
    public void TestBool(bool value)
    {
        Debug.Log("Received: " + value);
    }
}