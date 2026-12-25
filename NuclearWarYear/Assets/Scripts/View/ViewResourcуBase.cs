using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine;

namespace Assets.Scripts.View
{
    public class ViewResourcуBase : MonoBehaviour
    {
        public Button ButtonCloseResource;
        public Text textPopulation;
        private void Start()
        {

            ButtonCloseResource.onClick.AddListener(() => ButtonCloseResourceMethod());
        }
        public virtual void SetResourceMethodTable(MenuScript menuScript, List<Sprite> LiderImageList, List<Sprite> FlagImageList, CountryLider countryLider)
        {
            Debug.Log("179   com Lid DEAD ROCK  GetDefence  t   = " );

        }
        public virtual void SetMessage(string message)
        {

            textPopulation.GetComponent<Text>().text = message;
        }
        void ButtonCloseResourceMethod()
        {

            Destroy(gameObject);
        }
    }
}
