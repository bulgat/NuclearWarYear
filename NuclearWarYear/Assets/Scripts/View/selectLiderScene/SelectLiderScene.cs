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
    [SerializeField, Tooltip("максимальное количество выбираемых лидеров")]
    private int MaxSelectLider = 4;

    // id выбранных лидеров в порядке выбора
    private readonly List<int> _selectedLiderIdList = new List<int>();
    // быстрый доступ к переключателю лидера по его id (для сброса при превышении лимита)
    private readonly Dictionary<int, SelectLiderOne> _selectLiderOneMap = new Dictionary<int, SelectLiderOne>();

    void Start()
    {
        StartButton.onClick.AddListener(() => StartMethod());
        int count = 0;
        foreach (var lider in SelectLiderOneList) {
            var selectLiderOne = lider.GetComponent<SelectLiderOne>();
            var scenarioLider = GlobalParam.ParamLiderList[count];
            bool defaultSelect = count < MaxSelectLider;
            selectLiderOne.Init(LiderPortraitList, FlagImageList, scenarioLider, defaultSelect, ChangeSelect);
            _selectLiderOneMap[scenarioLider.Id] = selectLiderOne;
            if (defaultSelect)
            {
                _selectedLiderIdList.Add(scenarioLider.Id);
            }
            count++;
        }
        SaveSelectLider();
    }
    void ChangeSelect(int id,bool toggle)
    {
        if (toggle)
        {
            if (_selectedLiderIdList.Contains(id))
            {
                return;
            }
            if (_selectedLiderIdList.Count >= MaxSelectLider)
            {
                // Нельзя выбрать больше MaxSelectLider лидеров - сбрасываем переключатель
                if (_selectLiderOneMap.TryGetValue(id, out var selectLiderOne) && selectLiderOne.toggle != null)
                {
                    selectLiderOne.toggle.SetIsOnWithoutNotify(false);
                }
                Debug.Log("0610   SelectLiderScene   нельзя выбрать больше " + MaxSelectLider + " лидеров");
                return;
            }
            _selectedLiderIdList.Add(id);
        }
        else
        {
            _selectedLiderIdList.Remove(id);
        }
        SaveSelectLider();
        Debug.Log("0610   SelectLiderScene   id = " + id + " = " + toggle +
                  " selected = " + string.Join(",", _selectedLiderIdList));
    }

    private void SaveSelectLider()
    {
        GlobalParam.SelectLiderIdList = new List<int>(_selectedLiderIdList);
    }

    void StartMethod() {
        SaveSelectLider();
        SceneManager.LoadScene(GlobalParam.Scene.GameScene.ToString(), LoadSceneMode.Single);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
