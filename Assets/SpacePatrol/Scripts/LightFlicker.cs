using UnityEngine;

namespace SpacePatrol
{
    [RequireComponent(typeof(Light))]
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField] float amount = 0.12f;
        [SerializeField] float speed = 2.4f;
        [SerializeField, Range(0, 1)] float dropChance = 0.02f;

        public float Power { get; set; } = 1;

        Light source;
        float baseIntensity, seed, drop = 1;

        void Awake()
        {
            source = GetComponent<Light>();
            baseIntensity = source.intensity;
            seed = Random.value * 100;
        }

        void Update()
        {
            if (Random.value < dropChance * Time.deltaTime * 10) drop = 0.25f;
            drop = Mathf.MoveTowards(drop, 1, Time.deltaTime * 6);
            float noise = Mathf.PerlinNoise(seed, Time.time * speed) - 0.5f;
            source.intensity = baseIntensity * (1 + noise * 2 * amount) * drop * Power;
        }
    }
}
