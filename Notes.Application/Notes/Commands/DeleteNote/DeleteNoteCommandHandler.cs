using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.DeleteNote
{
    public class DeleteNoteCommandHandler : IRequestHandler<DeleteNoteCommand>
    {
        private INotesDbContext _dbContext;

        public DeleteNoteCommandHandler(INotesDbContext dbContext) => _dbContext = dbContext;
      
        public async Task Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
        {
            var note = await _dbContext.Notes.FindAsync(new [] { request.NoteId }, cancellationToken);

            if (note == null)
                throw new Exception("[DeleteNoteCommandHandler]: note = null");

            _dbContext.Notes.Remove(note);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
