using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{
    //public GameObject GameOver;
    //[SerializeField] private UI_FadeScreen fadeScreen;
    [SerializeField] private Button restartButton; //重开
    [SerializeField] private Button quitGame; //退游

    private void Start()
    {
        quitGame.onClick.AddListener(() => //监听退出游戏按键
        {
            if (quitGame != null)
                Application.Quit();
            else
                return;
        });
        restartButton.onClick.AddListener(() => //监听退出游戏按键
        {
            if (restartButton != null)
            {
                SceneManager.LoadScene(0); //0号场景
                Time.timeScale = 1f;
            }
            else
                return;
        });
    }

    /*public void Restart()
    {
        GameOver.SetActive(false);
        //SceneManager.LoadScene("MainScene");//restart转到主场景
    }
    public void MainMenu()
    {
        GameOver.SetActive(false); 
        //SceneManager.LoadScene("MainMenu"); //转到开始菜单场景
    }

    public void setactive(bool active) //封装SetActive用于状态机deadstate，不能直接用SetActive
    {
        GameOver.SetActive(active);
    }*/
}