using System;
using System.Collections.Generic;

namespace Multimediaphoto.Models;

public partial class TblMovie
{
    public int MovieId { get; set; }

    public string? MovieTitle { get; set; }

    public DateOnly? ReleaseDate { get; set; }

    public string? VideoFile { get; set; }
}
