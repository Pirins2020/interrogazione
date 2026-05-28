using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interrogazione
{
    public class State
    {
        public string Name { get; set; }
        public FieldArmy Army = new FieldArmy("name", 450000, 1350, 5000, 1750, 175 );
        public NavalFleet Fleet = new NavalFleet(160, 40, 2, 200);
        public AirForce AirForce = new AirForce("name", 500, 70, 350);
        public bool resa = false;
        public bool accordoDiPace = false;
        public State(string name)
        {
            Name = name;
        }
    }
}
