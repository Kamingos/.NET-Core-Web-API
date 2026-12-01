using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.UpdateNote
{
    public record UpdateNoteCommand(Guid NoteId, Guid UserId, string Title, string Description) : IRequest;
}
