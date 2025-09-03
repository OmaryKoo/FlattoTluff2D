using UnityEngine;

public class Platform : MonoBehaviour
{
    public GameObject[] obstacles; //장애물 오브젝트들
    private bool stepped = false; // 플레이어 캐릭터가 밟았는지.

    //컴포넌트가 활성화될 때마다 매번 실행되는 메서드


    private void OnEnable()
    {
        //발판을 리셋 처리
        stepped = false;

        for (int i = 0; i < obstacles.Length; i++)
        {
            if (Random.Range(0, 3) == 0)  //  1/3
            {
                obstacles[i].SetActive(true);
            }
            else
            {
                obstacles[i].SetActive(false);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Player" && !stepped)
        {
            stepped = true;
            GameManager.instance.AddScore(10);
        }
    }
}

