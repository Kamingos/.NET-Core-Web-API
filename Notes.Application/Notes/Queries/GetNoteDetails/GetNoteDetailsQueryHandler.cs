using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interfaces;
using Notes.Application.Notes.Querries.GetNoteDetails;

namespace Notes.Application.Notes.Queries.GetNoteDetails
{
    public class GetNoteDetailsQueryHandler : IRequestHandler<GetNoteDetailsQuery, NoteDetailsVm>
    {
        private INotesDbContext _dbContext;

        public GetNoteDetailsQueryHandler(INotesDbContext dbContext) => _dbContext = dbContext;
     
        public async Task<NoteDetailsVm> Handle(GetNoteDetailsQuery request, CancellationToken cancellationToken)
        {
            var note = await _dbContext.Notes.FirstOrDefaultAsync(note => note.NoteId == request.NoteId, cancellationToken);

            if (note == null)
                throw new Exception("[GetNoteDetailsQueryHandler]: note = null");

            return note.GetNoteDetailsVm();
        }
    }
}