using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FarmersMarket
{
    public class Stall
    {

        //Declarations
        [JsonInclude] public Farmer Farmer;
        [JsonInclude] public List<Produce> ProduceList;
        [JsonInclude] public bool StallStatus = false;

       /// Constructors
        public Stall(Farmer farmer) { 
            Farmer = farmer;
        }
        public Stall() { }

        //updates the stall status based on the number of produce items
        public void updateStallStatus()
        {
            if(ProduceList == null) { StallStatus = false; return; }
            if (ProduceList.Count >= 5)
            {
                StallStatus = true;
            }
            else
            {
                StallStatus = false;
            }
        }
    }
}
