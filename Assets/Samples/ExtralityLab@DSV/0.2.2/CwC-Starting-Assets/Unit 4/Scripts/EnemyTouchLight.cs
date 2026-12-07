using UnityEngine;
using ExtralityLab;

public class EnemyTouchLight : MonoBehaviour
{
    public MqttClientExampleBidirectional mqtt;
    private bool isRed = false;
    private bool sentFirst = false;
    private float lastTouch;

    void OnCollisionStay(Collision c)
    {
        if (c.gameObject.GetComponent<Enemy>() == null) return;
        lastTouch = Time.time;
        if (!isRed) { isRed = true; Send("red"); }
    }

    void Update()
    {
        if (!sentFirst && Time.time > 3f) { sentFirst = true; Send("green"); }
        if (isRed && Time.time - lastTouch > 0.3f) { isRed = false; Send("green"); }
    }
     
    void Send(string m)
    {
        try { if (mqtt != null) mqtt.PublishTopicValue(m); }
        catch (System.Exception e) { Debug.Log("MQTT not ready: " + e.Message); }
    }
}