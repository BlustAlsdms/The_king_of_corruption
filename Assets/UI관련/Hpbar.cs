using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Hpbar : MonoBehaviour
{
    [SerializeField]
    private Slider hpbar;

    private float maxHp = 100;
    private float curHp = 100;
    private float imsi;


    // Start is called before the first frame update
    void Start()
    {

        Debug.Log(hpbar);
        hpbar.value = (float) curHp / (float) maxHp;
        imsi = hpbar.value; // 초기값 설정
    }

    // Update is called once per frame
    void Update()
    {
        //체력바 테스트 명령어
        //     if(Input.GetKeyDown(KeyCode.Space))
        //     {
        //       if(curHp > 0)
        //       {
        //            curHp -= 10;
        //        }
        //        else
        //       {
        //            curHp = 0;
        //       }
        //        imsi = (float)curHp / (float)maxHp;
        //    }

        HandleHp();

        if (curHp <= 0)
        {
            SceneManager.LoadScene("tlfvo");
            
        }
    }
    private void HandleHp()
    {
        hpbar.value = imsi;
    }
    public void Recoverya()
    {
        if (curHp + 30 > 100)
        {
            curHp = 100;
        }
        else
        {
            curHp += 30;
        }

        // 체력 회복 후에 바로 imsi 값을 업데이트합니다.
        imsi = (float)curHp / (float)maxHp;
    }
    public void Goblindamaged()
    {
        curHp -= 10;
        imsi = (float)curHp / (float)maxHp;
    }
    public void King()
    {
        curHp -= 25;
        imsi = (float)curHp / (float)maxHp;
    }
    
}
