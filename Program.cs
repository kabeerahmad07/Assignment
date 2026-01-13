// See https://aka.ms/new-console-template for more information
using System;

//Cars

Car c1 = new Car(1, "KHI-101", "2020", "Toyota", 2);
c1.PayTax();

Car c2 = new Car(2, "LHR-202", "2021", "Honda", 2);
c2.PassWithoutPayTax();

Car c3 = new Car(3, "ISB-303", "2022", "Suzuki", 2);
c3.PayTax();

Car c4 = new Car(4, "FSD-505", "2023", "Kia", 2300);
c4.PassWithoutPayTax();

//Bikes

Bike b1 = new Bike(5, "BIK-111", "2021", "Honda", 1);
b1.PayTax();

Bike b2 = new Bike(6, "BIK-222", "2020", "Yamaha", 1);
b2.PayTax();

Bike b3 = new Bike(7, "BIK-333", "2022", "Suzuki", 1);
b3.PayTax();

//Heavy Vehicles

HeavyVehicle h1 = new HeavyVehicle(8, "HV-808", "2019", "Hino", 4);
h1.PayTax();

HeavyVehicle h2 = new HeavyVehicle(9, "HV-909", "2020", "Isuzu", 4);
h2.PayTax();

HeavyVehicle h3 = new HeavyVehicle(10, "HV-100", "2022", "Daewoo", 4);
h3.PayTax();

HeavyVehicle h4 = new HeavyVehicle(11, "HV-111", "2018", "Volvo", 4);
h4.PassWithoutPayTax();

HeavyVehicle h5 = new HeavyVehicle(12, "HV-222", "2021", "Daewoo", 4);
h5.PayTax();

HeavyVehicle h6 = new HeavyVehicle(13, "HV-333", "2023", "MAN", 4);
h6.PassWithoutPayTax();

Console.WriteLine("Cars: " + ToolVehicle.TotalCars);
Console.WriteLine("Bikes: " + ToolVehicle.TotalBike);
Console.WriteLine("Heavy Vehicle: " + ToolVehicle.TotalHeavyVehicle);




Console.WriteLine("Total Vehicles: " + ToolVehicle.TotalVehicle);
Console.WriteLine("Tax Paying Vehicles: " + ToolVehicle.TotalTaxPayingVehicle);
Console.WriteLine("Total Tax Collected: $" + ToolVehicle.TotalTaxCollected);
Console.WriteLine("Tax not paying Vehicles: " + ToolVehicle.TotalNonTaxPayingVehicle);


Console.WriteLine("Press 1 to check total vehicles");
Console.WriteLine("Press 2 to check total tax paying vehicles");
Console.WriteLine("Press 3 to check total tax collected vehicles");
Console.WriteLine("Press 4 to check total non tax paying vehicles");

int Check = int.Parse(Console.ReadLine());
if (Check == 1)

    Console.WriteLine(ToolVehicle.TotalVehicle);
else if (Check == 2)
    Console.WriteLine(ToolVehicle.TotalTaxPayingVehicle);


else if (Check == 3)

    Console.WriteLine(ToolVehicle.TotalTaxCollected);

else if (Check == 4)

    Console.WriteLine(ToolVehicle.TotalNonTaxPayingVehicle);


public abstract class ToolVehicle
{
    public int vehicleId;
    public string? Regno;
    public string? Model;
    public string? Brand;
    public string? VehicleType;
    public decimal BasePrice;

    public static int TotalCars;
    public static int TotalBike;
    public static int TotalHeavyVehicle;
    public static int TotalVehicle;
    public static int TotalTaxPayingVehicle;
    public static int TotalNonTaxPayingVehicle;
    public static decimal TotalTaxCollected;


    public ToolVehicle(int Id, string Regno, string Model, string Brand, string VehicleType, decimal price)
    {
        this.vehicleId = Id;
        this.Regno = Regno;
        this.Model = Model;
        this.Brand = Brand;
        this.VehicleType = VehicleType;
        this.BasePrice = price;
        TotalVehicle++;


    }

    public abstract void PayTax();

    public void PassWithoutPayTax()
    {
        TotalNonTaxPayingVehicle++;
    }



}

//Cars

public class Car : ToolVehicle
{


    public Car(int Id, string Regno, string Model, string Brand, decimal price) : base(Id, Regno, Model, Brand, "car", price)
    {
        this.vehicleId = Id;
        this.Regno = Regno;
        this.Model = Model;
        this.Brand = Brand;
        this.BasePrice = price;
        TotalCars++;
    }

    public override void PayTax()
    {
        TotalTaxCollected += 2;
        TotalTaxPayingVehicle++;
    }
}

//Bikes
public class Bike : ToolVehicle
{


    public Bike(int Id, string Regno, string Model, string Brand, decimal price) : base(Id, Regno, Model, Brand, "bike", price)
    {
        this.vehicleId = Id;
        this.Regno = Regno;
        this.Model = Model;
        this.Brand = Brand;
        this.BasePrice = price;
        TotalBike++;
    }

    public override void PayTax()
    {
        TotalTaxCollected += 1;
        TotalTaxPayingVehicle++;
    }
}

//Heavy Vehicle

public class HeavyVehicle : ToolVehicle
{


    public HeavyVehicle(int Id, string Regno, string Model, string Brand, decimal price) : base(Id, Regno, Model, Brand, "HeavyVehicle", price)
    {
        this.vehicleId = Id;
        this.Regno = Regno;
        this.Model = Model;
        this.Brand = Brand;
        this.BasePrice = price;
        TotalHeavyVehicle++;
    }

    public override void PayTax()
    {
        TotalTaxCollected += 4;
        TotalTaxPayingVehicle++;
    }
}