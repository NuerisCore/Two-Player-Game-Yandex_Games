using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Unit : MonoBehaviour
{
    public int Command = 1;
    public float Speed = 4.0f;
    public float APM = 60.0f;
    public float StartAt = 0.0f;
    public int Damage = 10;
    public int Health = 100;
    public float AttackDistance = 3.25f;
    public bool MonoAttack = true;
    public GameObject StereoAttackPrefab;
    public GameObject MonoAttackEffectPrefab;
    public GameObject SpawnAttack;
    public GameObject Effect;
    public Transform spawnSpawn;
    public Animator ani;
    public bool RestartAttackAni = false;
    public bool TeleportToLessHP = false;
    public string NameOfAttAni;
    //
    //
    private Transform _thisTr;
    private Transform _target;
    private bool _canAttack;

    private void Start()
    {        
        if (TeleportToLessHP) Invoke("Sicl2", 1f);
        else Invoke("Sicl", 2f);
        _thisTr = transform;

        AttackDistance -= Random.Range(-0.5f, 0.5f);
    }

    private void Update()
    {
        if (Command == 1) tag = "Unit_1P";
        else if (Command == 2) tag = "Unit_2P";
        else tag = "Untagged";

        if (Health <= 0)
        {
            aniSet(false, false, false, false, true);
            Destroy(gameObject, 2f);
            CancelInvoke("Attack");
            CancelInvoke("restani");
            GetComponent<Collider>().enabled = false;
            if (Command == 1) Drawer.units1.Remove(this);
            else if (Command == 2) Drawer.units2.Remove(this);
            tag = "Untagged";
            Command = 0;
            return;
        }

        if (Drawer._isMenu || Drawer._spawn_inPROGRESS) return;

        if (_target == null)
        {
            _target = FindNearestTag();
            aniSet(false, true, false, false, false);
        }
        else
        {
            if (Dis(_target, _thisTr) <= AttackDistance)
            {
                aniSet(true, false, false, false, false);
                _thisTr.LookAt(_target);
            }
            else
            {
                _thisTr.position = Vector3.MoveTowards(_thisTr.position, _target.position, Speed * Time.deltaTime);
                _thisTr.LookAt(_target);
                aniSet(false, false, true, false, false);
            }
        }
    }

    private void Sicl()
    {
        Invoke("Sicl", 1f);
        _target = FindNearestTag();
    }
    private void Sicl2()
    {
        Invoke("Sicl2", 3f);

        if (Drawer._isMenu || Drawer._spawn_inPROGRESS) return;
        FindLeddHPTag();
        _target = FindNearestTag();
    }

    public void aniSet(bool attack, bool stay, bool walk, bool hit, bool die)
    {
        ani.SetBool("isAttacking", attack);
        ani.SetBool("isStaying", stay);
        ani.SetBool("isWalking", walk);
        ani.SetBool("isGet", hit);
        ani.SetBool("isDieing", die);

        if (!_canAttack && attack)
        {
            _canAttack = attack;
            Invoke("Attack", StartAt);
        }
        else if (_canAttack && !attack)
        {
            _canAttack = attack;
            CancelInvoke("Attack");
            CancelInvoke("restani");
        }
    }

    private void Attack()
    {
        Invoke("Attack", 60f / APM);
        if (RestartAttackAni) ani.Play(NameOfAttAni);

        if (_target == null) return;

        if (MonoAttackEffectPrefab != null)
        {
            _target.GetComponent<Unit>().Health -= Damage;
            var a = Instantiate(MonoAttackEffectPrefab, _thisTr.position + new Vector3(0f, 3f, 0f), Quaternion.identity);
            if (a.GetComponent<DirectParticle>())
            {
                a.transform.position = transform.position + new Vector3(0f, 3f, 0f);
                var b = a.GetComponent<DirectParticle>();
                b.startPosition = _thisTr.position + new Vector3(0f, 3f, 0f);
                b.targetPosition = _target.position + new Vector3(0f, 3f, 0f);
            }
            else if (a.GetComponent<DirectObject>())
            {
                var f = a.GetComponent<DirectObject>();
                f.positions.Add(_thisTr.position + new Vector3(0f, 3f, 0f));
                f.positions.Add(_target.position + new Vector3(0f, 3f, 0f));
            }
            else
            {
                a.transform.position = _target.position + new Vector3(0f, 3f, 0f);
            }
            Destroy(a, 2f);
            if (_target.GetComponent<Unit>().Health <= 0) _target = null;
            //else _target.GetComponent<Unit>().aniSet(false, false, false, true, false);
        }
        else if (StereoAttackPrefab != null)
        {
            var a = FindNearestsTag();
            if (a != null && a.Length >= 1)
            {
                if (a[0].GetComponent<Unit>().Health > 0) a[0].GetComponent<Unit>().Health -= Damage;
                var eff = Instantiate(StereoAttackPrefab, _thisTr.position + new Vector3(0f, 3f, 0f), Quaternion.identity);
                var f = eff.GetComponent<DirectObject>();
                f.positions.Add(_thisTr.position + new Vector3(0f, 3f, 0f));
                f.positions.Add(a[0].transform.position + new Vector3(Random.Range(-2f, 2f), Random.Range(5f, 8f), Random.Range(-2f, 2f)));
                f.positions.Add(a[0].transform.position + new Vector3(0f, 3f, 0f));

                if (a.Length >= 2)
                {
                    if (a[1].GetComponent<Unit>().Health > 0) a[1].GetComponent<Unit>().Health -= Damage;
                    f.positions.Add(a[0].transform.position + new Vector3(Random.Range(-2f, 2f), Random.Range(5f, 8f), Random.Range(-2f, 2f)));
                    f.positions.Add(a[1].transform.position + new Vector3(0f, 3f, 0f));

                    if (a.Length >= 3)
                    {
                        if (a[2].GetComponent<Unit>().Health > 0) a[2].GetComponent<Unit>().Health -= Damage;
                        f.positions.Add(a[0].transform.position + new Vector3(Random.Range(-2f, 2f), Random.Range(5f, 8f), Random.Range(-2f, 2f)));
                        f.positions.Add(a[2].transform.position + new Vector3(0f, 3f, 0f));
                    }
                }
                Destroy(eff, 2.5f);
            }
        }
        else if (SpawnAttack != null)
        {
            var eff = Instantiate(SpawnAttack, spawnSpawn.position, Quaternion.identity);
            eff.GetComponent<Unit>().Command = Command;
            if (Command == 1) Drawer.units1.Add(eff.GetComponent<Unit>());
            else if (Command == 2) Drawer.units2.Add(eff.GetComponent<Unit>());
            if (g1 == null) g1 = eff;
            else if (g2 == null) g2 = eff;
            else if (g3 == null) g3 = eff;
            else if (g4 == null) g4 = eff;
            else if (g5 == null) g5 = eff;
            else
            {
                g1.GetComponent<Unit>().Health = 0;
                g1 = g2;
                g2 = g3;
                g3 = g4;
                g4 = g5;
                g5 = eff;
            }
        }
        else
        {
            var eff = Instantiate(Effect, _thisTr.position + new Vector3(0f, 0f, 0f), Quaternion.identity);
            GetNearbyObjects();
            Health = 0;
            Destroy(eff, 2.5f);
        }
    }

    private GameObject g1;
    private GameObject g2;
    private GameObject g3;
    private GameObject g4;
    private GameObject g5;

    Transform FindNearestTag()
    {
        GameObject[] objectsWithTag = null;
        if (Command == 1) objectsWithTag = GameObject.FindGameObjectsWithTag("Unit_2P");
        else if (Command == 2) objectsWithTag = GameObject.FindGameObjectsWithTag("Unit_1P");
        if (objectsWithTag == null || objectsWithTag.Length <= 0) return null;
        GameObject nearestObject = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPosition = transform.position;

        foreach (GameObject obj in objectsWithTag)
        {
            float distance = Vector3.Distance(currentPosition, obj.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestObject = obj;
            }
        }

        return nearestObject.transform;
    }

    Transform FindLeddHPTag()
    {
        GameObject[] objectsWithTag = null;
        if (Command == 1) objectsWithTag = GameObject.FindGameObjectsWithTag("Unit_2P");
        else if (Command == 2) objectsWithTag = GameObject.FindGameObjectsWithTag("Unit_1P");
        if (objectsWithTag == null || objectsWithTag.Length <= 0) return null;
        GameObject nearestObject = null;
        float minDistance = 0f;
        Vector3 currentPosition = transform.position;

        foreach (GameObject obj in objectsWithTag)
        {
            float distance = Vector3.Distance(currentPosition, obj.transform.position);
            if (distance > minDistance)
            {
                minDistance = distance;
                nearestObject = obj;
            }
        }

        if (nearestObject != null) _thisTr.position = nearestObject.transform.position + new Vector3(Random.Range(-2, 2), 0, Random.Range(-2, 2));
        return nearestObject.transform;
    }

    GameObject[] FindNearestsTag()
    {
        GameObject[] objectsWithTag = null;
        if (Command == 1) objectsWithTag = GameObject.FindGameObjectsWithTag("Unit_2P");
        else if (Command == 2) objectsWithTag = GameObject.FindGameObjectsWithTag("Unit_1P");
        if (objectsWithTag == null || objectsWithTag.Length <= 0) return null;

        Vector3 currentPosition = transform.position;

        // Сортировка по расстоянию
        GameObject[] sortedObjects = objectsWithTag
            .OrderBy(obj => Vector3.Distance(currentPosition, obj.transform.position))
            .ToArray();

        // Возвращаем 3 ближайших объекта (или меньше, если объектов меньше)
        return sortedObjects.Take(3).ToArray();
    }

    public void GetNearbyObjects()
    {
        // Находим все объекты с указанным тегом
        GameObject[] objectsWithTag = null;
        if (Command == 1) objectsWithTag = GameObject.FindGameObjectsWithTag("Unit_2P");
        else if (Command == 2) objectsWithTag = GameObject.FindGameObjectsWithTag("Unit_1P");
        if (objectsWithTag == null || objectsWithTag.Length <= 0) return;

        //List<GameObject> foundObjects = new List<GameObject>();

        // Проверяем расстояние до каждого объекта
        foreach (GameObject obj in objectsWithTag)
        {
            float distance = Vector3.Distance(_thisTr.position, obj.transform.position);
            if (distance <= 5.75f)
            {
                obj.GetComponent<Unit>().Health -= Damage;
                //foundObjects.Add(obj);
            }
        }

        // Возвращаем массив найденных объектов
    }

    //private void OnDrawGizmos()
    //{
    //    if (StereoAttackPrefab == null && MonoAttackEffectPrefab == null)
    //    {
    //        Gizmos.color = Color.yellow;
    //        Gizmos.DrawWireSphere(transform.position, 5.75f);
    //    }
    //}

    float Dis(Transform a, Transform b)
    {
        return Vector3.Distance(a.position, b.position);
    }
}
