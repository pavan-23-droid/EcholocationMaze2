using UnityEngine;
using System.Collections;

public class EcholocationPulse : MonoBehaviour
{
    public Light pulseLight;
    public float maxRange = 14f;
    public float pulseDuration = 1.6f;
    public float cooldown = 1.8f;

    private bool canPulse = true;

    void Start()
    {
        if (pulseLight != null) pulseLight.range = 0f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canPulse)
        {
            StartCoroutine(DoPulse());
        }
    }

    IEnumerator DoPulse()
    {
        canPulse = false;
        float timer = 0f;

        while (timer < pulseDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / pulseDuration;
            pulseLight.range = Mathf.Sin(progress * Mathf.PI) * maxRange;
            yield return null;
        }

        pulseLight.range = 0f;
        yield return new WaitForSeconds(cooldown - pulseDuration);
        canPulse = true;
    }
}