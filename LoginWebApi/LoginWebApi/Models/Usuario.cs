using System;
using System.Collections.Generic;

namespace LoginWebApi.Models;

public partial class Usuario
{
    public int Usuarioid { get; set; }

    public string Usuario1 { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public bool Estado { get; set; }

    public DateTime? Fechamod { get; set; }

    public int Rolid { get; set; }

    public virtual Rol Rol { get; set; } = null!;
}
