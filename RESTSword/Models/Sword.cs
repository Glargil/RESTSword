namespace RESTSword.Models
{
    public class Sword
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int PowerLevel { get; set; }
        public override string ToString()
        { 
        return $"Sword Object = Name: {Name}, Power Level: {PowerLevel}, Description: {Description}";
        }
    }
}
