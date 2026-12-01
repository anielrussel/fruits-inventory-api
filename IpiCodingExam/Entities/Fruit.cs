namespace IpiCodingExam.Entities
{
    public class Fruit
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public float Price { get; set; }
        public int Stock { get; set; }
    }
}
