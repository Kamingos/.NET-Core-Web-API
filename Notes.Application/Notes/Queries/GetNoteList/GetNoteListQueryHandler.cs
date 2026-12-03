using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Queries.GetNoteList
{
    public class GetNoteListQueryHandler : IRequestHandler<GetNoteListQuery, NoteListVm>
    {
        private INotesDbContext _dbContext;

        public GetNoteListQueryHandler(INotesDbContext dbContext) =>_dbContext = dbContext;
        
        public async Task<NoteListVm> Handle(GetNoteListQuery request, CancellationToken cancellationToken)
        {
            var notesList = _dbContext.Notes.Where(note => note.UserId == request.UserId);

            var convertedResult = await notesList
                .Select(note => new NoteLookupDto(note.NoteId, note.Title))
                .ToListAsync(cancellationToken);

            return new NoteListVm { Notes = convertedResult };
        }
    }
}
