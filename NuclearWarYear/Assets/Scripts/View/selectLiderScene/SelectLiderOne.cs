using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.Model.scenario;
using System;

public class SelectLiderOne : MonoBehaviour
{
    [SerializeField, Tooltip("Включить")]
    public Toggle toggle;
    Action<int,bool> _changeSelect;
    ScenarioLider _scenarioLider;

    void Start()
    {
        
        toggle.onValueChanged.AddListener(OnToggleChanged);
    }
    public void Init(
        List<Sprite> LiderPortraitList,
        List<Sprite> FlagImageList,
        ScenarioLider scenarioLider,
        bool onToggle,
        Action<int,bool> changeSelect)
    {
        var liderFrame = gameObject.transform.GetChild(0);
        ViewLiderButton viewLiderButton = liderFrame.GetComponent<ViewLiderButton>();

        viewLiderButton.InitPierce(LiderPortraitList, FlagImageList, scenarioLider);
        viewLiderButton.LiderPierce();
        toggle.SetIsOnWithoutNotify(onToggle);
        _changeSelect = changeSelect;
        _scenarioLider = scenarioLider;
    }

    void OnToggleChanged(bool isOn)
    {
        Debug.Log("Состояние переключателя: " + isOn);
        _changeSelect(_scenarioLider.Id, isOn);
    }

    void Update()
    {
        
    }
}
