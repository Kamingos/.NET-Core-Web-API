using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Domain
{
    public class Note
    {
        public Guid UserId { get; set; }
        public Guid NoteId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? EditTime { get; set; }
    }
}
