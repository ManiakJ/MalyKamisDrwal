using System;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private GameObject[] Drewnoitem;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Siekiera"))
        {
            Debug.Log("Siekiera weszla w drzewo");
            gameObject.SetActive(false);
            FizykaDrewnoItem();
        }
    }

    void FizykaDrewnoItem()
    {
        Drewnoitem = GameObject.FindGameObjectsWithTag("DrewnoItem");
        
        if (gameObject.activeSelf == false)
        {
            foreach (var Drewno in Drewnoitem)
            {
                Drewno.AddComponent<Rigidbody>();
            }       
        }
    }
}
