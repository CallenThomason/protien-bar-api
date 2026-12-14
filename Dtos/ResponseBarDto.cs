using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace protien_bar_api.Dtos
{
    public class ResponseBarDto
    {
          public int Id {get; set;}
         public string Name {get; set;} = string.Empty; 
           public string Brand {get; set;} = string.Empty; 
        public int Calories {get; set;} 
        public int Protein{get; set;}
        public bool HasTried {get; set;}
        public string Review {get; set;} = string.Empty; 
        public int Rating {get; set;}
    }
}