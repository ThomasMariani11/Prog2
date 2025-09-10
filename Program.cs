using Actividad1.Domain;
using Actividad1.Servicies;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;

FacturaService oService = new FacturaService();

try
{
    List<Factura> lf = oService.GetFacturas();
    if (lf.Count > 0)
        foreach (Factura factura in lf)
            Console.WriteLine(factura);
            
    else
        Console.WriteLine("no hay facturas");
}catch(Exception ex)
{ Console.WriteLine($"ocurrio un error: {ex}"); }

Console.WriteLine("\nObtener un factura por id - GetById");
Factura? factura1 = oService.GetFacturaById(1);
if(factura1 != null)
{
    Console.WriteLine(factura1);
}
else
{
    Console.WriteLine("no hay factura");
}
bool resultDelete = oService.DeleteFactura(1);
if (resultDelete)
{
    Console.WriteLine("se ha eliminado la factura");
}
else
{
    Console.WriteLine("No hay factura con ese nro");
}
Console.WriteLine("\nCrear una nueva factura - SaveProduct");

Factura f = new Factura();
f.nroFactura = 2;
f.Fecha = DateTime.ParseExact("07/03/2010", "dd/MM/yyyy", CultureInfo.InvariantCulture);
f.cliente = "Thomas";

bool resultsave = oService.SaveFactura(f);
if (resultsave)
{
    Console.WriteLine("se ha creado la factura");
}
else
{
    Console.WriteLine("no se ha podido crear la factura");
}


