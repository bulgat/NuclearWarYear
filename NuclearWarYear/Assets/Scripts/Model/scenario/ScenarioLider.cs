using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.Model.scenario
{
    public class ScenarioLider
    {
        public int Id { get; private set; }
        public string Name { set; get; }
        public int FlagId { set; get; }
        public int GraphicId { get; }
        public List<string> NameCity { get; }

        public ScenarioLider(
            int id,
            int flagId,
            string name,
            int graphicId, 
            List<string> nameCity)
        {
            this.Id = id;
            this.FlagId = flagId;
            this.Name = name;
            this.GraphicId = graphicId;
            this.NameCity = nameCity;
        }

    }
}
