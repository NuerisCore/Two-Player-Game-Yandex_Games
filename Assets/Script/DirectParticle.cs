using UnityEngine;

public class DirectParticle : MonoBehaviour
{
    public ParticleSystem particleSystem;
    public Vector3 startPosition = new Vector3(0, 0, 0);  // Начальная позиция
    public Vector3 targetPosition = new Vector3(1, 1, 1); // Целевая позиция
    public float speed = 5f;  // Скорость движения частиц
    public float stopDistance = 0.1f;  // Минимальное расстояние для остановки
    public GameObject endEffect;
    public Vector3 addEffectPos;
    private ParticleSystem.Particle[] particles;

    void Start()
    {
        // Устанавливаем стартовую позицию для системы частиц
        transform.position = startPosition;

        // Останавливаем эмиссию, так как мы создаем частицу вручную
        particleSystem.Stop();

        // Создаем одну частицу
        EmitParticle();
    }

    void Update()
    {
        // Обновляем позиции частиц каждый кадр
        if (particles != null && particles.Length > 0)
        {
            for (int i = 0; i < particles.Length; i++)
            {
                // Двигаем частицу к целевой точке
                Vector3 currentPos = particles[i].position;
                Vector3 direction = (targetPosition - currentPos).normalized;
                particles[i].position += direction * speed * Time.deltaTime;

                // Проверяем, достигла ли частица целевой позиции
                if (Vector3.Distance(currentPos, targetPosition) <= stopDistance)
                {
                    particles[i].remainingLifetime = 0; // Устанавливаем оставшееся время жизни частицы в 0, чтобы остановить её
                    if (endEffect != null) Instantiate(endEffect, targetPosition + addEffectPos, Quaternion.identity);
                }
            }

            // Обновляем частицы в системе
            particleSystem.SetParticles(particles, particles.Length);
        }
    }

    void EmitParticle()
    {
        ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();
        emitParams.position = startPosition;  // Стартовая позиция частицы
        particleSystem.Emit(emitParams, 1);  // Эмитируем одну частицу

        // Получаем массив частиц
        particles = new ParticleSystem.Particle[particleSystem.main.maxParticles];
        particleSystem.GetParticles(particles);
    }
}

