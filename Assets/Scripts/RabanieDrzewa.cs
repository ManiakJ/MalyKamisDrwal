using System;
using Unity.VisualScripting;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private GameObject drewnoItem;
    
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
        Transform drewno = transform.parent.Find("DrewnoItemy");
        Debug.Log(drewno.childCount);

        for (int i = 0; i < drewno.childCount; i++)
        {
            if (gameObject.activeSelf == false)
            {
                drewno.transform.parent.Find("DrewnoItemy").GetChild(i).AddComponent<Rigidbody>();
                Debug.Log("drewno" + i);
            }
        }

    }
}




/*

Transform drewnoitemy = transform.Find("DrewnoItemy");

       for (int i = 0; i < drewnoitemy.childCount; i++)
       {
           GameObject gowno = drewnoitemy.GetChild(i).gameObject;

           if (gameObject.activeSelf == false)
           {
               gowno.AddComponent<Rigidbody>();
           }
       }
       
   }

*/