using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Lable_Walking : MonoBehaviour
{
    public float maxSpeed;
    public float jumpPower;
    public float attackCooldown = 0.5f;
    public float attackMoveSpeed = 3.0f;

    public float Damage;

    private Rigidbody2D rigid;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private bool isAttacking = false;
    private float nextAttackTime;
    private Vector2 attackDirection;

    public GameObject melee; // melee 서브 오브젝트를 여기에 연결합니다.



    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    

    public Transform pos;
    public Vector2 boxSize;

    private void Update()
    {
        // 플레이어 점프
        if (Input.GetButtonDown("Jump") && !animator.GetBool("Rebel_Jump"))
        {
            rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            animator.SetBool("Rebel_Jump", true);
        }
        // 플레이어 이동시 발생하는 마찰력 저항 명령어
        if (Input.GetButtonUp("Horizontal"))
        {
            rigid.linearVelocity = new Vector2(rigid.linearVelocity.normalized.x * 0.5f, rigid.linearVelocity.y);
        }

        // 방향전환
        if (Input.GetButton("Horizontal"))
        {
            bool flipX = Input.GetAxisRaw("Horizontal") == -1;
            spriteRenderer.flipX = flipX;

            // melee 서브 오브젝트의 좌표를 반전시킴
            Vector3 meleePosition = melee.transform.localPosition;
            meleePosition.x = flipX ? -Mathf.Abs(meleePosition.x) : Mathf.Abs(meleePosition.x);
            melee.transform.localPosition = meleePosition;
        }


        // 평타 동작 실행
        if (Input.GetKeyDown(KeyCode.J) && !isAttacking && Time.time > nextAttackTime)
        {
            //오브젝트 감지 센서
            Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(pos.position, boxSize, 0);
            //오브젝트가 센서 안에 있을때 
            foreach (Collider2D collider in collider2Ds)
            {
                //그 오브젝트의 태크가 '몬스터'일시 
                if (collider.tag == "Monster")
                {
                    collider.GetComponent<MonsterAI>().TakeDamage(Damage);
                }
            }
            Attack();

        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(pos.position, boxSize);
    }

    private void Attack()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        int randomAttack = Random.Range(0, 2);
        PlayAnimation(randomAttack);

        StartCoroutine(ResetAttack());
    }

    private void PlayAnimation(int atkNum)
    {
        animator.SetFloat("Blend", atkNum);
        animator.SetTrigger("Rebel_Attack");
    }

    private IEnumerator ResetAttack()
    {
        // 쿨타임 만큼 대기 후 isAttacking 변수를 false로 변경하여 다시 공격 가능하도록 설정
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");
        rigid.AddForce(Vector2.right * h, ForceMode2D.Impulse);

        if (rigid.linearVelocity.x > maxSpeed)
        {
            rigid.linearVelocity = new Vector2(maxSpeed, rigid.linearVelocity.y);
            animator.SetBool("Rebel_run", true);
        }
        else if (rigid.linearVelocity.x < maxSpeed * (-1))
        {
            rigid.linearVelocity = new Vector2(maxSpeed * (-1), rigid.linearVelocity.y);
            animator.SetBool("Rebel_run", true);
        }
        else
        {
            animator.SetBool("Rebel_run", false);
        }

        if (isAttacking)
        {
            rigid.linearVelocity = new Vector2(attackDirection.x * attackMoveSpeed, rigid.linearVelocity.y);
        }
        else
        {
            // isAttacking 상태가 아닐 때는 기본 속도로 이동하도록 설정
            float h1 = Input.GetAxisRaw("Horizontal");
            rigid.linearVelocity = new Vector2(h1 * maxSpeed, rigid.linearVelocity.y);
        }

        Debug.DrawRay(rigid.position, Vector3.down, new Color(0, 1, 0));
        RaycastHit2D rayHit = Physics2D.Raycast(rigid.position, Vector3.down, 1, LayerMask.GetMask("Platform"));
        if (rigid.linearVelocity.y < 0)
        {
            if (rayHit.collider != null)
            {
                if (rayHit.distance < 1.1f)
                {
                    animator.SetBool("Rebel_Jump", false);
                }
            }
        }
    }
    public void Powerup()
    {
       Damage += 10f;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Monster"))
        {
            // "몬스터"와의 접촉 시 밀쳐내는 힘 설정
            float pushForce = 5f; // 밀쳐내는 힘의 세기를 조절하세요

            // 접촉한 오브젝트의 Rigidbody2D 가져오기
            Rigidbody2D otherRigidbody = collision.gameObject.GetComponent<Rigidbody2D>();
            if (otherRigidbody != null)
            {
                // "몬스터" 오브젝트의 위치와 플레이어의 위치를 비교하여 밀쳐내는 방향 설정
                Vector2 pushDirection = (otherRigidbody.position - rigid.position).normalized;

                // 밀쳐내는 힘을 적용
                otherRigidbody.AddForce(pushDirection * pushForce, ForceMode2D.Impulse);
            }
        }
    }

    
}