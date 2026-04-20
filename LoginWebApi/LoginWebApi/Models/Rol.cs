using System;
using System.Collections.Generic;

namespace LoginWebApi.Models;

public partial class Rol
{
    public int Rolid { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Estado { get; set; }

    public DateTime? Fechamod { get; set; }

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
