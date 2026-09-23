using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MonsterAI : MonoBehaviour
{
    Rigidbody2D rigid;
    public int nextMoce;
    Animator anim;
    SpriteRenderer spriteRenderer;

    public float MonsterHP = 200;
    public GameObject melee;
    public GameObject Range;
    public Transform pos;
    public Vector2 boxSize;
    public GameObject target;
    public GameObject target2;
    public int type;
    
    public int Pattern;  //보스 패턴 변수

    public int Mspped;

    private float attackCooldown = 1f;
    bool isAttacking = false;
    private float nextAttackTime = 0f;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        Invoke("Think", 4);
        Invoke("KingPattern", 5f);
    }

    void Update()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(pos.position, boxSize, 0);

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.tag == "Player")
            {
                if (!isAttacking && Time.time >= nextAttackTime)
                {
                    if(type == 3){
                        if(Pattern == 0){
                            Attack();
                        }
                    }
                    else
                    {
                        Attack();
                    }
                        
                        
                }
            }
        }
    }
    //바닥 감지 선
    void FixedUpdate()
    {
        rigid.linearVelocity = new Vector2(nextMoce, rigid.linearVelocity.y);

        Vector2 frontVec = new Vector2(rigid.position.x + nextMoce * 0.8f, rigid.position.y - 0.7f);
        Debug.DrawRay(frontVec, Vector3.down, new Color(0, 1, 0));
        RaycastHit2D rayHit = Physics2D.Raycast(frontVec, Vector3.down, 1, LayerMask.GetMask("Platform"));

        if (rayHit.collider == null)
        {
            Turn();
        }

        if (MonsterHP <= 0)
        {
            PlayAnimation(2);
            Invoke("Death", 0.5f);
        }
        //공격범위 시스템 좌우 이동
        Vector3 meleePosition = melee.transform.localPosition;

        if (nextMoce == 1)
        {
            meleePosition.x = Mathf.Abs(meleePosition.x);
        }
        else if (nextMoce == -1)
        {
            meleePosition.x = -Mathf.Abs(meleePosition.x);
        }
        melee.transform.localPosition = meleePosition;

        //공격범위 이미지 좌우이동
        Vector3 RangePosition = Range.transform.localPosition;

        if (nextMoce == 1)
        {
            RangePosition.x = Mathf.Abs(RangePosition.x);
        }
        else if (nextMoce == -1)
        {
            RangePosition.x = -Mathf.Abs(RangePosition.x);
        }
        Range.transform.localPosition = RangePosition;


    }
    //죽음 명령어 (+ 부패의 왕이 죽을시 승리씬 이동)
    public void Death()
    {
        target2.GetComponent<Gold>().GoldUp();
        Destroy(this.gameObject);
        if (type == 3)
        {
            PlayAnimation(2);
            SceneManager.LoadScene("tmdfl");

        }
    }
    //공격범위 파란색으로 표시해주기
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(pos.position, boxSize);
    }
    // 이동 명령어
    void Think()
    {
        nextMoce = Random.Range(-1, 2);

        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", nextThinkTime);

        anim.SetInteger("WalkSpeed", nextMoce);

        if (nextMoce != 0)
            spriteRenderer.flipX = nextMoce == 1;

        //nextMoce *= 3;
        
    }
    //부패의 왕 전용 패턴들 사용
    void KingPattern()
    {
        if(type == 3)
        {
            Pattern = Random.Range(1, 4);

            //부패 마법 쓰기
            if(Pattern == 1)
            {
                PlayAnimation(2);
                Invoke("ads", 2f);
            }
            else if(Pattern == 2)
            {
                PlayAnimation(3);
                Invoke("ads", 2f);
            }
            else if(Pattern == 3)
            {
                PlayAnimation(2);
                Invoke("ads", 2f);
            }
            else
            {
                Invoke("ads", 2f);
            }
        }
    }
    // 부패의 왕 패턴 변수 조정
    void ads()
    {
        Pattern = 0;
        Invoke("KingPattern", 3f);
    }

    
    //좌우 반전
    void Turn()
    {
        nextMoce = nextMoce * -1;
        spriteRenderer.flipX = nextMoce == 1;
        CancelInvoke();
        Invoke("Think", 4);
        
    }
    // 데미지 코드
    public void TakeDamage(float damage)
    {
        MonsterHP -= damage;
    }

    // 공격 명령 (몬스터의 코드에 따라 공격형태가 달라짐)
    private void Attack()
    {
        PlayAnimation(0);
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;
        //Invoke("Attack2", 0.9f);
        //부패한 고블린
        if(type == 1)
        {
            Invoke("Attack2", 0.9f); // animationDuration은 0번 동작의 길이입니다.
        }
        //부패한 바위 고블린
        if (type == 2)
        {
            Invoke("Attack3", 0.5f);
        }
        // 부패의 왕
        if (type == 3)
        {
            Invoke("Attack4", 0.9f);
        }


    }
    //부패한 고블린 공격
    private void Attack2()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(pos.position, boxSize, 0);

        foreach (Collider2D collider in collider2Ds)
        {
            PlayAnimation(1);
            if (collider.tag == "Player")
            {
                target.GetComponent<Hpbar>().Goblindamaged();
            }
        }

        isAttacking = false; // 공격이 끝난 후 false로 설정
    }
    //바위 고블린 공격
    private void Attack3()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(pos.position, boxSize, 0);

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.tag == "Player")
            {
                target.GetComponent<Hpbar>().Goblindamaged();
            }
        }

        isAttacking = false; // 공격이 끝난 후 false로 설정
    }
    //부패의 왕 공격
    private void Attack4()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(pos.position, boxSize, 0);

        foreach (Collider2D collider in collider2Ds)
        {   if(Pattern == 0){
                PlayAnimation(1);
                if (collider.tag == "Player")
                {
                    
                    target.GetComponent<Hpbar>().King();
                }
            }
        }

        isAttacking = false; // 공격이 끝난 후 false로 설정
    }
    private void PlayAnimation(int atkNum)
    {
        anim.SetFloat("Blend", atkNum);
        anim.SetTrigger("A");
    }
    private IEnumerator ResetAttack()
    {
        // 쿨타임 만큼 대기 후 isAttacking 변수를 false로 변경하여 다시 공격 가능하도록 설정
        if(type == 1)
        {
            yield return new WaitForSeconds(1f);
        }
        if(type == 2)
        {
            yield return new WaitForSeconds(1f);
        }
        if(type == 3)
        {
            yield return new WaitForSeconds(0.5f);
        }
            

        isAttacking = false;
    }
}






    