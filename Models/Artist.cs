using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASA2.Models;

[Table("Artist")]
public partial class Artist
{
    [Key]
    public int Id { get; set; }

    [Unicode(false)]
    public string? Name { get; set; }

    [Unicode(false)]
    public string? Type { get; set; }

    public bool IsDelete { get; set; }

    [InverseProperty("IdNavigation")]
    public virtual ArtistBand? ArtistBand { get; set; }

    [InverseProperty("IdNavigation")]
    public virtual ArtistSolo? ArtistSolo { get; set; }
}
