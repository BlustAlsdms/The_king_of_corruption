using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttackShame : MonoBehaviour
{
    public static int Attack_Shamel = 10;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<Text>().text = $"°ø°Ý·Â : {Attack_Shamel.ToString()}";
    } 
}
