using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interfaces;
using Notes.Domain;

namespace Notes.Application.Notes.Commands.UpdateNote
{
    public class UpdateNoteCommandHandler : IRequestHandler<UpdateNoteCommand>
    {
        private readonly INotesDbContext _dbContext;

        public UpdateNoteCommandHandler(INotesDbContext dbContext) => 
            _dbContext = dbContext;
        
        public async Task Handle(UpdateNoteCommand request, CancellationToken cancellationToken)
        {
            Note? note = await _dbContext.Notes.FirstOrDefaultAsync(note => (note.NoteId == request.NoteId), cancellationToken);

            if (note == null)
                throw new Exception("[UpdateNoteCommandHandler]: note == null");

            note.Title = request.Title;
            note.Description = request.Description;
            note.EditTime = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
