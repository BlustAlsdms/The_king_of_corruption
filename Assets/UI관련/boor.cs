using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boor : MonoBehaviour
{

    public GameObject targetObj;
    
    public GameObject toObj;

    // Start is called before the first frame update

    //쿨타임 메소드
    private IEnumerator TeleportRoutine()
    {
        yield return null;
        targetObj.transform.position = toObj.transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            if(Input.GetKeyDown(KeyCode.UpArrow))
            {
                targetObj = collision.gameObject;
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    { 
        if(collision.CompareTag("Player"))
        {
            if(Input.GetKeyDown(KeyCode.UpArrow))
            {
                StartCoroutine(TeleportRoutine());
            }
        }
    }
}
