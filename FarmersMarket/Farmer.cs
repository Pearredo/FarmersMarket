using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FarmersMarket
{
    public class Farmer
    {
        /// The name of the farmer
        [JsonInclude] public string name;

        /// Initializes a new instance of the Farmer class with the specified name.
        public Farmer(string name)
        {
            this.name = name;
        }
    }
}
