using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Drawer : MonoBehaviour
{
    public static Drawer instance;
    public static List<Unit> units1 = new List<Unit>();
    public static List<Unit> units2 = new List<Unit>();
    public static int player_turn;
    public static bool _spawn_inPROGRESS;
    public static bool _attack_inPROGRESS;
    public static bool _isMenu;
    public static bool _ai_mod;
    public int id_of_spawn;
    public GameObject[] objectToSpawn;  // Префаб объекта, который будет спавниться
    public int[] prices;
    public Camera mainCamera;         // Камера, через которую идет просмотр (обычно это MainCamera)
    public GameObject[] gameObjects;

    public TMP_Text wonText;
    public TMP_Text schetText;

    public int CoinsOf_1_;
    public int CoinsOf_2_;

    public static int ROUND = 0;

    public TMP_Text price_Text;

    private void Awake()
    {
        instance = this;
    }

    public void setActive(int id)
    {
        if (gameObjects[id].activeSelf) gameObjects[id].SetActive(false);
        else if (!gameObjects[id].activeSelf) gameObjects[id].SetActive(true);
    }

    public void UN_AI()
    {
        _ai_mod = false;
    }

    public void StartSpawning()
    {
        if (!_ai_mod)
        {
            _isMenu = false;
            _spawn_inPROGRESS = true;

            if ((player_turn == 0 || player_turn == 2) && units2.Count > 0)
            {
                player_turn = 1;
                CameraMover.is1Stay = true;
                CameraMover.is2Stay = false;
                CameraMover.is3Stay = false;
                setActive(0);
                setActive(1);
            }
            else if ((player_turn == 0 || player_turn == 1) && units1.Count > 0)
            {
                player_turn++;
                CameraMover.is1Stay = false;
                CameraMover.is2Stay = true;
                CameraMover.is3Stay = false;
                setActive(0);
                setActive(1);
            }
            else if (player_turn == 1)
            {
                newRound();
                player_turn++;
                CameraMover.is1Stay = false;
                CameraMover.is2Stay = true;
                CameraMover.is3Stay = false;
            }
        }
        else StartSpawning_AI();
    }

    public void StartSpawning_AI()
    {
        _isMenu = false;
        _spawn_inPROGRESS = true;
        _ai_mod = true;

        if ((player_turn == 0 || player_turn == 2) && units2.Count > 0)
        {
            player_turn = 1;
            CameraMover.is1Stay = true;
            CameraMover.is2Stay = false;
            CameraMover.is3Stay = false;
            setActive(0);
            setActive(2);
            AI.instance.StartSpawn();
            AI.instance2.StartSpawn();
        }
        else if ((player_turn == 0 || player_turn == 1) && units1.Count > 0)
        {
            player_turn++;
            CameraMover.is1Stay = false;
            CameraMover.is2Stay = true;
            CameraMover.is3Stay = false;
            setActive(0);
            setActive(2);
            AI.instance.StartSpawn();
            AI.instance2.StartSpawn();
        }
        else if (player_turn == 1)
        {
            newRound();
            player_turn++;
            CameraMover.is1Stay = false;
            CameraMover.is2Stay = true;
            CameraMover.is3Stay = false;
        }
    }


    public void StartAttack()
    {
        if (units2.Count > 0 && units1.Count > 0)
        {
            player_turn = 0;
            _spawn_inPROGRESS = false;
            _attack_inPROGRESS = true;
            _isMenu = false;
            CameraMover.is1Stay = false;
            CameraMover.is2Stay = false;
            CameraMover.is3Stay = true;
     
            if (!_ai_mod)
            {
                setActive(1);
                setActive(2);
                setActive(3);
            }
        }
    }

    public void StopAttack()
    {
        setActive(4);

        _attack_inPROGRESS = false;
        player_turn = 1;
        _spawn_inPROGRESS = false;
        _isMenu = false;
        CameraMover.is1Stay = false;
        CameraMover.is2Stay = true;
        CameraMover.is3Stay = false;
        GetComponent<ToButton>().ButtonFor_____________________________________________________________________________();

        if (_ai_mod)
        {
            //setActive(1);
            setActive(3);
        }

        for (int i = 0; i < units1.Count; i++)
        {
            if (units1[i] != null) 
            {
                testObject = units1[i].gameObject;
                Destroy(testObject);
            } 
        }
        units1.Clear();

        for (int i = 0; i < units2.Count; i++)
        {
            if (units2[i] != null)
            {
                testObject = units2[i].gameObject;
                Destroy(testObject);
            }           
        }
        units2.Clear();

        if (ROUND == 3)
        {
            setActive(4);
            ROUND = 0;
            CoinsOf_1_ = 0;
            CoinsOf_2_ = 0;
        }
    }

    public void newRound()
    {
        ROUND++;
        if (ROUND != 1) setActive(4);
        CoinsOf_1_ = 1750 * ROUND;
        CoinsOf_2_ = 1750 * ROUND;
    }

    private void Start()
    {
        player_turn = 1;
        _spawn_inPROGRESS = false;
        _isMenu = false;
        CameraMover.is1Stay = false;
        CameraMover.is2Stay = true;
        CameraMover.is3Stay = false;
    }

    private GameObject testObject;
    public Text[] texts;

    void Update()
    {
        if (_attack_inPROGRESS && (units1.Count <= 0 || units2.Count <= 0))
        {
            if (units1.Count <= 0) wonText.text = texts[1].text;
            else if (_ai_mod && units2.Count <= 0) wonText.text = texts[2].text;
            else if (units2.Count <= 0) wonText.text = texts[0].text;
            StopAttack();
        }

        if (player_turn == 1) price_Text.text = CoinsOf_1_.ToString();
        else if (player_turn == 2) price_Text.text = CoinsOf_2_.ToString();
        else price_Text.text = "0";

        // Проверяем нажатие левой кнопки мыши
        if (!_isMenu && Input.GetMouseButtonDown(0) && _spawn_inPROGRESS && !EventSystem.current.IsPointerOverGameObject())
        {
            // Создаем луч из позиции камеры через точку клика на экране
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // Проверяем, попал ли луч в какую-то поверхность
            if (Physics.Raycast(ray, out hit))
            {
                // Если попали, спавним объект в точке столкновения
                if (player_turn == 1 && hit.collider.name == "Col1P" && !_ai_mod)
                {
                    if (CoinsOf_1_ >= prices[id_of_spawn])
                    {
                        CoinsOf_1_ -= prices[id_of_spawn];
                        var a = Instantiate(objectToSpawn[id_of_spawn], new Vector3(hit.point.x, 0f, hit.point.z), Quaternion.identity);
                        a.GetComponent<Unit>().Command = 1;
                        units1.Add(a.GetComponent<Unit>());
                    }   
                }
                else if (player_turn == 2 && hit.collider.name == "Col2P")
                {
                    if (CoinsOf_2_ >= prices[id_of_spawn])
                    {
                        CoinsOf_2_ -= prices[id_of_spawn];
                        var a = Instantiate(objectToSpawn[id_of_spawn], new Vector3(hit.point.x, 0f, hit.point.z), Quaternion.identity);
                        a.GetComponent<Unit>().Command = 2;
                        units2.Add(a.GetComponent<Unit>());
                    }    
                }
            }
        }
    }

    public void ChangeSpaawning(int id)
    {
        id_of_spawn = id;
    }
}
