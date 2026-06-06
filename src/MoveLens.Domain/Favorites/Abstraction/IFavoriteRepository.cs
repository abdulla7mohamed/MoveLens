using MoveLens.Domain.Favorites.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoveLens.Domain.Favorites.Abstraction
{
    public interface IFavoriteRepository
    {
        Task<Favorite?> GetByUserAndItemAsync(Guid userId, Guid itemId, CancellationToken cancellationToken = default);
        void Add(Favorite favorite);
        void Remove(Favorite favorite);
    }
}
