using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class AI : MonoBehaviour
{
    public bool a;
    public static AI instance;
    public static AI instance2;
    public GameObject[] Melee; // Массив объектов для спавна
    public Transform[] meleePoses; // Массив позиций для спавна
    public float spawnInterval = 2.0f; // Интервал спавна
    public int patternIndex = 0; // Индекс шаблона спавна (от 0 до 9)
    public int[] prices; // Индекс шаблона спавна (от 0 до 9)
    private int currentSpawnIndex = 0; // Текущий индекс для спавна

    private List<int> availablePositions; // Доступные для спавна позиции

    private void Start()
    {
        if (a) instance = this;
        else instance2 = this;
    }

    public void StartSpawn()
    {
        // Инициализация списка доступных позиций
        ResetAvailablePositions();

        // Запуск процесса спавна с указанным интервалом
        StartCoroutine(SpawnMelee());
    }

    // Сброс списка доступных позиций
    void ResetAvailablePositions()
    {
        availablePositions = new List<int>();
        for (int i = 0; i < meleePoses.Length; i++)
        {
            availablePositions.Add(i);
        }
    }

    private void LateUpdate()
    {
        if (Drawer._ai_mod && a && !Drawer._attack_inPROGRESS && Drawer.instance.CoinsOf_1_ < 240
            && Drawer._spawn_inPROGRESS)
        {
            Invoke("ass", 1.5f);
            Debug.LogError("123");    
        }
    }

    public void ass()
    {
        Drawer.instance.StartAttack();
        StopCoroutine(SpawnMelee());
        CancelInvoke("ass");
    }

    IEnumerator SpawnMelee()
    {
        // Выбор и удаление позиции из доступных
        int randomPosIndex = availablePositions[Random.Range(0, availablePositions.Count)];
        availablePositions.Remove(randomPosIndex);
        patternIndex = Random.Range(0, 9);

        for (; true; )
        {

            randomPosIndex = availablePositions[Random.Range(0, availablePositions.Count)];
            availablePositions.Remove(randomPosIndex);

            switch (patternIndex)
            {
                case 0:
                    RandomSpawn(randomPosIndex);
                    break;
                case 1:
                    SequentialSpawn(randomPosIndex);
                    break;
                case 2:
                    SkipOneSpawn(randomPosIndex);
                    break;
                case 3:
                    MirrorSpawn(randomPosIndex);
                    break;
                case 4:
                    SpiralSpawn(randomPosIndex);
                    break;
                case 5:
                    CenterToEdgeSpawn(randomPosIndex);
                    break;
                case 6:
                    EdgeToCenterSpawn(randomPosIndex);
                    break;
                case 7:
                    AcceleratingSpawn(randomPosIndex);
                    break;
                case 8:
                    NonRepeatingRandomSpawn(randomPosIndex);
                    break;
                case 9:
                    AlternatingMeleeSpawn(randomPosIndex);
                    break;
            }
            yield return new WaitForSeconds(0.25f);
            currentSpawnIndex++; // Увеличиваем индекс спавна
            if (Drawer.instance.CoinsOf_1_ < 240) break;
        }
    }

    void RandomSpawn(int posIndex)
    {
        // Случайный объект спавнится на переданную позицию
        int randomMeleeIndex = (Random.Range(0, Melee.Length) + currentSpawnIndex) % Melee.Length;
        GameObject a = Instantiate(Melee[randomMeleeIndex], meleePoses[posIndex].position, Quaternion.identity);
        afterSpawn(a, randomMeleeIndex);
    }

    void SequentialSpawn(int posIndex)
    {
        // Спавн по порядку
        int meleeIndex = currentSpawnIndex % Melee.Length;
        GameObject a = Instantiate(Melee[meleeIndex], meleePoses[posIndex].position, Quaternion.identity);
        afterSpawn(a, meleeIndex);
    }

    void SkipOneSpawn(int posIndex)
    {
        // Спавн через один объект
        int meleeIndex = (currentSpawnIndex + 1) % Melee.Length;
        GameObject a = Instantiate(Melee[meleeIndex], meleePoses[posIndex].position, Quaternion.identity);
        afterSpawn(a, meleeIndex);
    }

    void MirrorSpawn(int posIndex)
    {
        // Зеркальный спавн
        int mirrorIndex = meleePoses.Length - 1 - (currentSpawnIndex % meleePoses.Length);
        int meleeIndex = currentSpawnIndex % Melee.Length;
        GameObject a = Instantiate(Melee[meleeIndex], meleePoses[mirrorIndex].position, Quaternion.identity);
        afterSpawn(a, meleeIndex);
    }

    void SpiralSpawn(int posIndex)
    {
        // Спиральный спавн
        int meleeIndex = (currentSpawnIndex + 1) % Melee.Length;
        GameObject a = Instantiate(Melee[meleeIndex], meleePoses[posIndex].position, Quaternion.identity);
        afterSpawn(a, meleeIndex);
    }

    void CenterToEdgeSpawn(int posIndex)
    {
        // Спавн от центра к краям
        int meleeIndex = currentSpawnIndex % Melee.Length;
        GameObject a = Instantiate(Melee[meleeIndex], meleePoses[posIndex].position, Quaternion.identity);
        afterSpawn(a, meleeIndex);
    }

    void EdgeToCenterSpawn(int posIndex)
    {
        // Спавн с краев к центру
        int meleeIndex = (currentSpawnIndex + 1) % Melee.Length;
        GameObject a = Instantiate(Melee[meleeIndex], meleePoses[posIndex].position, Quaternion.identity);
        afterSpawn(a, meleeIndex);
    }

    void AcceleratingSpawn(int posIndex)
    {
        // Спавн с ускорением
        spawnInterval = Mathf.Max(0.1f, spawnInterval - 0.05f); // Уменьшаем интервал
        int meleeIndex = currentSpawnIndex % Melee.Length;
        GameObject a = Instantiate(Melee[meleeIndex], meleePoses[posIndex].position, Quaternion.identity);
        afterSpawn(a, meleeIndex);
    }

    void NonRepeatingRandomSpawn(int posIndex)
    {
        // Случайный спавн без повторений
        int meleeIndex = currentSpawnIndex % Melee.Length;
        GameObject a = Instantiate(Melee[meleeIndex], meleePoses[posIndex].position, Quaternion.identity);
        afterSpawn(a, meleeIndex);
    }

    void AlternatingMeleeSpawn(int posIndex)
    {
        // Чередование объектов Melee
        int alternatingIndex = (currentSpawnIndex % 2 == 0) ? 0 : 1;
        GameObject a = Instantiate(Melee[alternatingIndex % Melee.Length], meleePoses[posIndex].position, Quaternion.identity);
        afterSpawn(a, alternatingIndex);
    }

    void afterSpawn(GameObject ob, int id)
    {
        ob.GetComponent<Unit>().Command = 1;
        Drawer.units1.Add(ob.GetComponent<Unit>());
        Drawer.instance.CoinsOf_1_ -= prices[id];
    }
}


