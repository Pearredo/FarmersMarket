using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FarmersMarket
{
    //produce must be either a fruit or vegetable
    public enum ProduceType{
        [JsonInclude]
        Fruit,
        Vegetable
    }
    public class Produce
    {
        //Declarations
        [JsonInclude]public ProduceType type;
        [JsonInclude]public string name;
        [JsonInclude] public int stock;

        /// Initializes a new instance of the Produce class with the specified type and name.
        public Produce(string s, string name) {
            this.name = name;

            if (s == "v")
            {
                this.type = ProduceType.Vegetable;
            }
            else if (s == "f"){
                this.type= ProduceType.Fruit;
            }
            this.stock = 0;
        }

        public Produce() { }

        /// Updates the stock of the produce by the specified amount.
        public void updateStock(int i)
        {
            this.stock += i;
        }
    }
}
