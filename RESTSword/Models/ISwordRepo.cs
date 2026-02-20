namespace RESTSword.Models
{
    public interface ISwordRepo
    {
        public IEnumerable<Sword> GetAllSwords();
        public Sword? GetSwordById(int id);
        public Sword AddSword(Sword swordToAdd);
        public Sword? DeleteSword(int id);
        public Sword? UpdateSword(int id, Sword updatedSword);

    }
}
