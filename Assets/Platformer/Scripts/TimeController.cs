using TMPro;
using UnityEngine;

public class TimeController : MonoBehaviour
{
    public TextMeshProUGUI textTime;

    private float time = 500;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;
        textTime.text = $"Time\n{((int)time).ToString()}";
    }
}
