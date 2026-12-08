using System;
using System.Collections.Generic;
using System.Text;

namespace MoniPet.Models
{
    internal class PetTask
    {
        
        public int ID { get; set; }
        public int PetID { get; set; }
        public Constants.ActivityType Type { get; set; }
        public TimeOnly Horario { get; set; }

    }
}
