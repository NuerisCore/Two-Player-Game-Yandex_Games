using UnityEngine;
using System.Collections.Generic;

public class DirectObject : MonoBehaviour
{
    public Transform objectToMove;  // Объект, который нужно двигать
    public List<Vector3> positions = new List<Vector3>();     // Массив позиций, по которым нужно двигаться
    public float speed = 5f;        // Скорость движения объекта
    public float stopDistance = 0.1f;  // Минимальное расстояние для остановки

    private int currentTargetIndex = 0;  // Индекс текущей цели (позиции)
    private bool isMoving = true;  // Флаг, обозначающий движение объекта
    public GameObject endEffect;
    public Vector3 addEffectPos;
    public Vector3 sizeOf;

    void Start()
    {
        // Устанавливаем объект на первую позицию, если есть позиции
        if (positions.Count > 0)
        {
            objectToMove.position = positions[0];
            currentTargetIndex = 1;  // Цель - вторая позиция
        }
    }

    void Update()
    {
        if (isMoving && positions.Count > 1)  // Двигаем только если есть больше 1 позиции
        {
            MoveToTarget();
        }
    }

    void MoveToTarget()
    {
        // Получаем текущую и целевую позиции
        Vector3 currentPos = objectToMove.position;
        Vector3 targetPos = positions[currentTargetIndex];

        // Двигаем объект к целевой точке
        Vector3 direction = (targetPos - currentPos).normalized;
        objectToMove.position += direction * speed * Time.deltaTime;

        // Проверяем, достиг ли объект целевой позиции
        if (Vector3.Distance(currentPos, targetPos) <= stopDistance)
        {
            // Устанавливаем объект точно в целевую точку
            objectToMove.position = targetPos;

            // Переходим к следующей позиции
            currentTargetIndex++;

            // Если достигли последней точки, остановка движения
            if (currentTargetIndex >= positions.Count)
            {
                isMoving = false;
                if (endEffect != null)
                {
                    var a = Instantiate(endEffect, transform.position + addEffectPos, Quaternion.identity);
                    //if (sizeOf.x != 0f) a.transform.localScale = sizeOf;
                }
            }
        }
    }
}


