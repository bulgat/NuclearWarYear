using Assets.Scripts.Model.param;
using Assets.Scripts.View;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using Assets.Scripts.View.selectLiderScene.SelectLiderOne;

public class SelectLiderScene : MonoBehaviour
{
    public Button StartButton;
    [SerializeField, Tooltip("список портретов лидеров")]
    public List<Sprite> LiderPortraitList;
    [SerializeField, Tooltip("список флагов")]
    public List<Sprite> FlagImageList;
    [SerializeField, Tooltip("список лидеров")]
    public List<GameObject> SelectLiderOneList;

    void Start()
    {
        StartButton.onClick.AddListener(() => StartMethod());
        int count = 0;
        foreach (var lider in SelectLiderOneList) {
            var selectLiderOne = lider.GetComponent<SelectLiderOne>();
            selectLiderOne.Init(LiderPortraitList, FlagImageList, GlobalParam.ParamLiderList[count],count<4, ChangeSelect);
            count++;
        }


    }
    void ChangeSelect(int id,bool toggle)
    {
        Debug.Log("0610   CommandIncident   Cou   = " + id+" = "+ toggle);
    }
    void StartMethod() {
        
        SceneManager.LoadScene(GlobalParam.Scene.GameScene.ToString(), LoadSceneMode.Single);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
