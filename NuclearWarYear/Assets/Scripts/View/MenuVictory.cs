using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Assets.Scripts.Model.param;
using TMPro;

public class MenuVictory : MonoBehaviour
{
    public Button ReturnButton;
    public TMP_Text VictoryText;

    void Start()
    {

        ReturnButton.onClick.AddListener(() => ReturnAttackMethod(ReturnButton));
        if (CheckVictory.PlayerWin == false)
        {
            if (CheckVictory.VictoryRating)
            {
                VictoryText.text = "Рейтинг врага перевалил за 100, отобрав у вас все шансы удержаться у власти, вас сместили. Народ прекращает войну, которая нужна была только вам, для удержания вашей власти.";
            }
            else { 
                VictoryText.text = "Вы проиграли";
            }
            
            return;
        }
        if (CheckVictory.VictoryRating) {
            VictoryText.text = "Ваш рейтинг перевалил за 100, отобрав все шансы у других лидеров на победу в глазах их избирателей, а значит их ждет смещение и подписание мира, с завершением ненужной войны, которая была нужна им только для поднятия их рейтинга и удержания власти в своих руках." ;
            return;
        }
        VictoryText.text = "Все ваши конкуренты уничтожены, чувствуете запах победы и радиоктивных осадков?" ;
    }
	void ReturnAttackMethod(Button buttonPressed)
	{
        SceneManager.LoadScene(GlobalParam.Scene.MenuStart.ToString(), LoadSceneMode.Single);
    }

    void Update()
    {
        
    }
}
