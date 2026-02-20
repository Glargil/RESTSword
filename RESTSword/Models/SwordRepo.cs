namespace RESTSword.Models
{
    public class SwordRepo : ISwordRepo
    {
        private readonly SwordDbContext _context;
        public SwordRepo(SwordDbContext context)
        { 
            _context = context;
        }
        public IEnumerable<Sword> GetAllSwords()
        {
            return _context.Swords;
        }

        public Sword? GetSwordById(int id)
        {
            return _context.Swords.Find(id);
        }

        public Sword AddSword(Sword swordToAdd)
        {
            _context.Swords.Add(swordToAdd);
            _context.SaveChanges();
            return swordToAdd;
        }
        public Sword? DeleteSword(int id)
        {
            var sword = GetSwordById(id);
            if (sword != null)
            {
                _context.Swords.Remove(sword);
                _context.SaveChanges();
                return sword;
            }
            return null;
        }

        public Sword? UpdateSword(int id, Sword updatedSword)
        {
            var swordToUpdate = GetSwordById(id);
            if (swordToUpdate != null)
            {
                swordToUpdate.Name = updatedSword.Name;
                swordToUpdate.PowerLevel = updatedSword.PowerLevel;
                swordToUpdate.Description = updatedSword.Description;
                _context.SaveChanges();
                return swordToUpdate;
            }
            return null;
        }


    }
}
