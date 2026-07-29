using Microsoft.EntityFrameworkCore;
using MoveLens.Domain.Favorites.Abstraction;
using MoveLens.Domain.Favorites.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Infrastructure.Persistence.Repositories.Favorites
{

    public class FavoriteRepository(AppDbContext _context) : IFavoriteRepository
    {

 

        public async Task<Favorite?> GetByUserAndItemAsync(Guid userId, Guid itemId, CancellationToken cancellationToken = default)
        {
        
            return await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.ItemId == itemId, cancellationToken);
        }

        public void Add(Favorite favorite)
        {
 
            _context.Favorites.Add(favorite);
        }

        public void Remove(Favorite favorite)
        {

            _context.Favorites.Remove(favorite);
        }

      
    }
}