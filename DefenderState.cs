using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interrogazione
{
    public class DefenderState
    {
        public string Name { get; set; }
        public FieldArmy Army = new FieldArmy("name", 130000, 1000, 5500, 1800, 100);
        public AirForce AirForce = new AirForce("name", 380, 0, 200);
        public NavalFleet Fleet = new NavalFleet(80, 4, 0, 60);
        public bool capitolazione = false;
        public bool accordoDiPace = false;
        public DefenderState(string name)
        {
            Name = name;
        }

    }
}
