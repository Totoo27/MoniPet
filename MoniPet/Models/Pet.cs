using MoniPet.Data;

namespace MoniPet.Models
{
    public class Pet
    {
        public int ID { get; set; }

        public int HouseID { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Specie { get; set; } = string.Empty;
        public string Race { get; set; } = string.Empty;

        public Constants.PetState State { get; set; }
    }
}
