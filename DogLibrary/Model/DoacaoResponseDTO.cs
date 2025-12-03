namespace DogLibrary.Model
{
    public class DoacaoResponseDTO
    {
        public string Id { get; set; }
        public string Tipo { get; set; }

        public string Name { get; set; }

        public int LifeMin { get; set; }
        public int LifeMax { get; set; }

        public int MaleWeightMin { get; set; }
        public int MaleWeightMax { get; set; }

        public int FemaleWeightMin { get; set; }
        public int FemaleWeightMax { get; set; }
    }
}
