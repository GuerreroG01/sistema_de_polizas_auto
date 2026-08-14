using Microsoft.EntityFrameworkCore;

namespace sistema_de_polizas_auto.Data.Seed;

public static class DataSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        ClienteSeed.Seed(modelBuilder);
        CoberturaSeed.Seed(modelBuilder);
    }
}