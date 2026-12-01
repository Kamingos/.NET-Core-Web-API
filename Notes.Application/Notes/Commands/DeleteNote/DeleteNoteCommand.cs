using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Commands.DeleteNote
{
    public record DeleteNoteCommand(Guid UserId, Guid NoteId) : IRequest;
}
