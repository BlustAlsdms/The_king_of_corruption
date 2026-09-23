using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Gold : MonoBehaviour
{
    public static int Gold1 = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<Text>().text = $"°ñµå : {Gold1.ToString()}";
        Gold1.ToString();
    }
    public void GoldUp()
    {
        Gold1 += 30;
    }
}
