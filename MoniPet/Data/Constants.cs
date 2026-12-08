namespace MoniPet.Data
{
    public static class Constants
    {

        public enum PetState : byte
        {
            InHouse = 0,
            InPark = 1,
            InVet = 2,
            OutHome = 3
        }

        public enum ActivityType : byte
        {
            Walk = 0,
            Bath = 1,
            Pills = 2,
            Eat = 3,
        }

    }
}