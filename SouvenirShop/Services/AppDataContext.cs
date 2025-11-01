using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SouvenirShop.Data;


namespace SouvenirShop.Services
{
    public static class AppDataContext
    {

        public static SouvenirDbContext DbContext { get; } = new SouvenirDbContext();


        public static Customer? CurrentCustomer { get; set; }
        public static Employee? CurrentEmployee { get; set; }
        public static string? CurrentRole { get; set; }
    }
}