using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;
using MediatR;

namespace InventorySystem.Application.Features.Inventory.Queries;

public record GetRecipesQuery() : IRequest<IEnumerable<Recipe>>;

public class GetRecipesQueryHandler : IRequestHandler<GetRecipesQuery, IEnumerable<Recipe>>
{
    private readonly IRepository<Recipe> _recipeRepository;

    public GetRecipesQueryHandler(IRepository<Recipe> recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<IEnumerable<Recipe>> Handle(GetRecipesQuery request, CancellationToken cancellationToken)
    {
        return await _recipeRepository.ListAsync();
    }
}
