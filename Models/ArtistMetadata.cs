using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace ASA2.Models
{
    public class ArtistMetadata
    {
    }
    public partial class Artist
    {
        public Artist() { this.Type = this.GetType().FullName; }

        private CustomContext db = new CustomContext();

        public void Create()
        {
            db.Add(this);
            db.SaveChanges();
        }
        public void Edit()
        {   
            if (this is Artist artist)
            {
                dynamic target = this;
                artist.Id = target.Id;
            }
            db.Update(this);
            db.SaveChanges();
        }
        public void Delete()
        {
            this.IsDelete = true;
            db.Update(this);
            db.SaveChanges();
        }
    }
}
