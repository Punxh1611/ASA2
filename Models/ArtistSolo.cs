using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASA2.Models;

[Table("Artist_Solo")]
public partial class ArtistSolo
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Gender { get; set; }

    [ForeignKey("Id")]
    [InverseProperty("ArtistSolo")]
    public virtual Artist IdNavigation { get; set; } = null!;
}
