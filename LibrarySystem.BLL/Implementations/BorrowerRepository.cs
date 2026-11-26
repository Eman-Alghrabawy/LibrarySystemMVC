using LibrarySystem.BLL.Interfaces;
using LibrarySystem.DAL.Data;
using LibrarySystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem.BLL.Implementations
{
    public class BorrowerRepository : GenericRepository<Borrower>, IBorrowerRepository
    {
        public BorrowerRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
