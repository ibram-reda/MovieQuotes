namespace MovieQuotes.Application.Features.Movies.Queries;
using Microsoft.EntityFrameworkCore;
using MovieQuotes.Application.Common.Models;
using MovieQuotes.Application.Features.Movies.Models;
using MovieQuotes.Application.Features.Movies.Queries;
using MovieQuotes.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


/// <summary> 
/// returns a list of existing folder names that are found in the database.
/// </summary>
public class GetExistedMovieFolderQueryHandler
{
    private readonly IMovieQUnitOfWork unitOfWork;
    public GetExistedMovieFolderQueryHandler(IMovieQUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<List<string>>> Handle(GetExistedMovieFolderQuery request, CancellationToken cancellationToken)
    {
        OperationResult<List<string>> res = new();


        var Existing = await unitOfWork.Movies.Query.
        Select(m => m.FolderName).ToListAsync(cancellationToken) ;
    
        res.Payload = Existing;
        return res;
    }
}
