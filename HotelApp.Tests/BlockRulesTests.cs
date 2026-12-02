using HotelApp.Domain.Blocks;
using HotelApp.Domain.Models.Objects.Block;

namespace HotelApp.Tests;

public class BlockRulesTests
{
    private static BlockAdd ValidBlock()
    {
        return new BlockAdd
        {
            HotelId = Guid.NewGuid(),
            Name = "Bloque A"
        };
    }

    [Fact]
    public void Un_bloque_valido_no_tiene_errores()
    {
        Assert.Null(BlockRules.Validate(ValidBlock()));
    }

    [Fact]
    public void El_hotel_es_obligatorio()
    {
        var block = ValidBlock();
        block.HotelId = Guid.Empty;

        Assert.Contains("hotel", BlockRules.Validate(block));
    }

    [Fact]
    public void El_nombre_es_obligatorio()
    {
        var block = ValidBlock();
        block.Name = " ";

        Assert.Contains("nombre", BlockRules.Validate(block));
    }

    [Fact]
    public void El_mensaje_de_duplicado_incluye_el_nombre()
    {
        Assert.Contains("Bloque A", BlockRules.DuplicateMessage("Bloque A"));
    }
}