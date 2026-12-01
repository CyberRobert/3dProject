
using UnityEngine;
using System.Collections;

public class LightFlicker : MonoBehaviour
{
    public Light stationLight;
    public Renderer lightFixture;
    public float normalIntensity = 2f;

    private Material fixtureMaterial;
    private Color originalEmission;

    void Awake()
    {
        fixtureMaterial = lightFixture.material;
        originalEmission = fixtureMaterial.GetColor("_EmissionColor");
    }

    void SetLight(float intensity)
    {
        stationLight.intensity = intensity;

        fixtureMaterial.SetColor(
            "_EmissionColor",
            originalEmission * (intensity / normalIntensity)
        );
    }

    IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(4f, 10f));

            SetLight(0.2f);

            yield return new WaitForSeconds(0.1f);

            SetLight(normalIntensity);

            yield return new WaitForSeconds(0.15f);

            SetLight(0.1f);

            yield return new WaitForSeconds(0.08f);

            SetLight(normalIntensity);
        }
    }
}
