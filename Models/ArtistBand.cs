using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASA2.Models;

[Table("Artist_Band")]
public partial class ArtistBand
{
    [Key]
    public int Id { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Since { get; set; }

    [ForeignKey("Id")]
    [InverseProperty("ArtistBand")]
    public virtual Artist IdNavigation { get; set; } = null!;
}
