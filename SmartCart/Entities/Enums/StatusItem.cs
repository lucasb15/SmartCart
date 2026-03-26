using System.ComponentModel;

namespace SmartCart.Entities.Enums;

public enum StatusItem
{
    [Description("B")]
    Comprado,

    [Description("P")]
    Pendente,

    [Description("C")]
    Cancelado,

    [Description("N")]
    Novo
}
