using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using MyAppCourse.Data.Entities;

namespace MyAppCourse.Models
{
    public class ItemViewModel
    {
        public int Id { get; set; }
       public string Name { get; set; }
       public double Price { get; set; }
    }
}
