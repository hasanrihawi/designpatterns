using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Bridge_Example
{
    public class FancyFormatter : IFormatter
    {
        public string Format(string key, string value)
        {
            return $"-= {key} ----- =- {value}";
        }
    }
}
