using System;
using System;

// Versão simplificada mas completa que atende aos requisitos:
// - Latitude entre -90 e 90
// - Longitude entre -180 e 180
// - Movimentos N/S/E/W com wrap-around
// - Implementações usando class (referência) e struct (valor)
// - Exemplos de retorno vs mutação in-place e passagem por cópia vs ref

static class Wrap
{
    public static decimal Latitude(decimal lat)
    {
        while (lat > 90m) lat -= 180m;
        while (lat < -90m) lat += 180m;
        return lat;
    }

    public static decimal Longitude(decimal lon)
    {
        while (lon > 180m) lon -= 360m;
        while (lon < -180m) lon += 360m;
        return lon;
    }
}

// Tipo por valor (struct)
public struct LocationStruct
{
    public decimal Latitude;
    public decimal Longitude;

    public LocationStruct(decimal lat, decimal lon)
    {
        Latitude = lat;
        Longitude = lon;
    }

    // Mutação in-place (modifica o próprio struct quando chamado sobre a variável)
    public void MoveNorthInPlace(decimal distance)
    {
        Latitude = Wrap.Latitude(Latitude + distance);
    }

    public void MoveEastInPlace(decimal distance)
    {
        Longitude = Wrap.Longitude(Longitude + distance);
    }

    // Tentar mudar por cópia: não afeta o original quando passado por valor
    public static void AttemptMutateByValue(LocationStruct loc, decimal addLat)
    {
        loc.Latitude += addLat; // altera só a cópia local
    }

    // Mutação por referência (ref) — altera o original
    public static void MutateByRef(ref LocationStruct loc, decimal addLat)
    {
        loc.Latitude = Wrap.Latitude(loc.Latitude + addLat);
    }

    public override string ToString() => $"Lat={Latitude}, Lon={Longitude}";
}

// Tipo por referência (class)
public class LocationClass
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public LocationClass(decimal lat, decimal lon)
    {
        Latitude = lat;
        Longitude = lon;
    }

    // Retorna uma nova instância (não altera a original)
    public LocationClass MoveNorthReturn(decimal distance)
    {
        return new LocationClass(Wrap.Latitude(Latitude + distance), Longitude);
    }

    // Mutação in-place: altera o objeto atual
    public void MoveNorthInPlace(decimal distance)
    {
        Latitude = Wrap.Latitude(Latitude + distance);
    }

    public override string ToString() => $"Lat={Latitude}, Lon={Longitude}";
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Exemplo Simplificado: class vs struct ===\n");

        // --- Struct: passagem por valor ---
        var s = new LocationStruct(10m, 20m);
        Console.WriteLine("Struct (valor):");
        Console.WriteLine($"  Inicial: {s}");
        LocationStruct.AttemptMutateByValue(s, 50m);
        Console.WriteLine($"  Após AttemptMutateByValue(s,50): {s}  (sem alteração esperada)");
        LocationStruct.MutateByRef(ref s, 50m);
        Console.WriteLine($"  Após MutateByRef(ref s,50): {s}  (alteração aplicada)\n");

        // --- Class: referência ---
        var c = new LocationClass(85m, 170m);
        Console.WriteLine("Class (referência):");
        Console.WriteLine($"  Inicial: {c}");
        var cReturned = c.MoveNorthReturn(10m);
        Console.WriteLine($"  MoveNorthReturn(10) retornou: {cReturned}  (original inalterado)");
        Console.WriteLine($"  Original após MoveNorthReturn: {c}");
        c.MoveNorthInPlace(10m);
        Console.WriteLine($"  Após MoveNorthInPlace(10): {c}  (original alterado)\n");

        // --- Demonstrar wrap-around (ex.: latitude > 90) ---
        var wrapExample = new LocationClass(95m, 190m);
        Console.WriteLine("Exemplo de wrap-around:");
        Console.WriteLine($"  Antes: {wrapExample}");
        wrapExample.MoveNorthInPlace(0m); // forçar normalização pela lógica do método
        wrapExample.Longitude = Wrap.Longitude(wrapExample.Longitude);
        wrapExample.Latitude = Wrap.Latitude(wrapExample.Latitude);
        Console.WriteLine($"  Depois (normalizado): {wrapExample}  (Lat esperado -85, Lon esperado -170)\n");

        Console.WriteLine("Demonstração concluída. Pressione Enter para sair.");
        Console.ReadLine();
    }
}
