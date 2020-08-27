using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyInput : MonoBehaviour
{
    int currentIndex = 0;
    GameObject[] hotBarSlots;

    bool takeInput;
    void OnGUI()
    {
        Event e = Event.current;

        if (e.isKey && Input.GetKeyDown(KeyCode.Alpha1))
        {
            currentIndex = 0;
        }
        if (e.isKey && Input.GetKeyDown(KeyCode.Alpha2))
        {
            currentIndex = 1;
        }
        if (e.isKey && Input.GetKeyDown(KeyCode.Alpha3))
        {
            currentIndex = 2;
        }
        if (e.isKey && Input.GetKeyDown(KeyCode.Alpha4))
        {
            currentIndex = 3;
        }
        if (e.isKey && Input.GetKeyDown(KeyCode.Alpha5))
        {
            currentIndex = 4;
        }
        if (e.isKey && Input.GetKeyDown(KeyCode.Alpha6))
        {
            currentIndex = 5;
        }
        if (e.isKey && Input.GetKeyDown(KeyCode.Alpha7))
        {
            currentIndex = 6;
        }
    }

}
