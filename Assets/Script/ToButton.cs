using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class ToButton : MonoBehaviour
{
    public int id;
    public GameObject[] OBJ1;
    public float amount;
    public GameObject OBJ2;
    public float doInMinutes;

    public Sprite[] spriteS;

    private void Start()
    {
        if (PlayerPrefs.HasKey("sound") && name == "sound_toggle")
        {
            if (PlayerPrefs.GetFloat("sound") == 1f)
            {
                GetComponent<Image>().sprite = spriteS[0];
                amount = 1;
                SoundsController.instance.SetValueOfSound(0f);
            }
            else
            {
                GetComponent<Image>().sprite = spriteS[1];
                amount = 0;
                SoundsController.instance.SetValueOfSound(-80f);
            }
        }
        else if (PlayerPrefs.HasKey("music") && name == "music_toggle")
        {
            if (PlayerPrefs.GetFloat("music") == 1f)
            {
                GetComponent<Image>().sprite = spriteS[0];
                amount = 1;
                SoundsController.instance.SetValueOfMusic(0f);
            }
            else
            {
                GetComponent<Image>().sprite = spriteS[1];
                amount = 0;
                SoundsController.instance.SetValueOfMusic(-80f);
            }
        }
    }

    public void ButtonFor_____________________________________________________________________________()
    {
        if (id == 0)
        {
            if (Drawer.ROUND == 3)
            {
                OBJ1[0].SetActive(true);
                OBJ1[1].SetActive(true);
            }
            else
            {
                OBJ1[2].SetActive(true);
            }
        }
        else if (id == 1)
        {
            if (amount == 0)
            {
                amount = 1;
                GetComponent<Image>().sprite = spriteS[0];
                if (name == "music_toggle")
                {
                    SoundsController.instance.SetValueOfMusic(0f);
                    PlayerPrefs.SetFloat("music", amount);
                }
                else if (name == "sound_toggle")
                {
                    SoundsController.instance.SetValueOfSound(0f);
                    PlayerPrefs.SetFloat("sound", amount);
                }
            }
            else if (amount == 1)
            {
                amount = 0;
                GetComponent<Image>().sprite = spriteS[1];
                if (name == "music_toggle")
                {
                    SoundsController.instance.SetValueOfMusic(-80f);
                    PlayerPrefs.SetFloat("music", amount);
                }
                else if (name == "sound_toggle")
                {
                    SoundsController.instance.SetValueOfSound(-80f);
                    PlayerPrefs.SetFloat("sound", amount);
                }
            }
        }
    }
}
