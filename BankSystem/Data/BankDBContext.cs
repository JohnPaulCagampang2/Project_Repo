
//DBCONTEXT NI!!

using Microsoft.EntityFrameworkCore;
using BankSystem.Models;

namespace BankSystem.Data
{
    public class BankDBContext : DbContext
    {
        public BankDBContext(DbContextOptions<BankDBContext> options) 
            : base(options)
        {
        }
        public DbSet<BankAccount> BankAccounts { get; set; }
    }
    }

