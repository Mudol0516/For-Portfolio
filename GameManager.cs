using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public float restartTime = 1f;

    [HideInInspector] public bool isGameover;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogWarning("씬에 2개 이상의 게임 매니저가 존재합니다.");
            Destroy(gameObject);
        }

        isGameover = false;
    }

    void Update()
    {
        if(isGameover) StartCoroutine(Gameover());
    }

    IEnumerator Gameover()
    {
        yield return new WaitForSeconds(restartTime);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
