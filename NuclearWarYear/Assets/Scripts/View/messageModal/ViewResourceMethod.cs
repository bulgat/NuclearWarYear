using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.Model.param;

namespace Assets.Scripts.View
{
    public class ViewResourceMethod:ViewResourcуBase
    {
        public override void SetResourceMethodTable(
            MenuScript menuScript,
            List<Sprite> LiderImageList,
            List<Sprite> FlagImageList,
            CountryLider countryLider
            )
        {
            


            //CountryLider liderPlayer = _mainModel.GetCurrenFlagPlayer();
   
            var imageLider = gameObject.transform.GetChild(0).GetChild(1);

            Image image = imageLider.GetComponent<Image>();
            if (image != null)
            {
                Debug.Log("0056   Seco   = " + new ViewLiderHelper().GetNumberSpriteLider(GlobalParam.ParamLiderList.FirstOrDefault(a => a.Id == countryLider.Id).GraphicId, 0));
                Debug.Log("0057  Se    = " + GlobalParam.ParamLiderList.FirstOrDefault(a => a.Id == countryLider.Id).GraphicId);
                image.sprite = LiderImageList[
                    new ViewLiderHelper().GetNumberSpriteLider(GlobalParam.ParamLiderList.FirstOrDefault(a => a.Id == countryLider.Id).GraphicId, 0)];
            }
            


            var childFlag = gameObject.transform.GetChild(0).GetChild(5);
                Transform flagLider = childFlag;
                flagLider.GetComponent<Image>().sprite = FlagImageList[
                     countryLider.FlagId-1];

            var textLider = gameObject.transform.GetChild(0).GetChild(3);
            if (textLider != null)
            {
                
                textLider.GetComponent<Text>().text = countryLider.Name;
            }
 
            SetMessage(
                " population " + countryLider.GetAllOwnPopulation()
                + "\n missle " + countryLider.GetMissleCount()
                + "\n bomber " + countryLider.GetBomberCount()
                + "\n defence " + countryLider.GetDefenceWeapon().Count()
                );
        }
        
    }
}
