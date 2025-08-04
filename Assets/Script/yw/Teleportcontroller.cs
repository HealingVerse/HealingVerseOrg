using System;
using System.Collections;
//using UnityEditor.Searcher;
using UnityEngine;

public class Teleportcontroller : MonoBehaviour
{

    public Collider teleportTrigger1;
    public Collider teleportTrigger2;
    public Transform spawnPoint1;
    public Transform spawnPoint2;

    public bool isTeleported1;
    public bool isTeleported2;


    private void Start()
    {
        isTeleported1 = false;
        isTeleported2 = false;
    }

    void Update()
    {
        if (isTeleported1)
        {
            StartCoroutine(teleportController(teleportTrigger2));
            StartCoroutine(teleportController(teleportTrigger1));
            isTeleported1 = false; // 상태 초기화
        }

        if (isTeleported2)
        {
            StartCoroutine(teleportController(teleportTrigger1));
            StartCoroutine(teleportController(teleportTrigger2));
            isTeleported2 = false; // 상태 초기화
        }
    }

    private IEnumerator teleportController(Collider trigger)
    {
        trigger.enabled = false;
        yield return new WaitForSeconds(3f);
        trigger.enabled = true;
    }

    public void setIsTeleported1True()
    {
        isTeleported1 = true;
    }

    public void setIsTeleported2True()
    {
        isTeleported2 = true;
    }

}