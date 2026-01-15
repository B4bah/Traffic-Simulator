using System;
using System.Collections.Generic;
using System.IO;

struct Point
{
    public double x;
}

struct Transport
{
    public string name;
    public double range;
    public Point basePoint;
    public double speed;
}

struct Route
{
    public Point startPoint;
    public Point endPoint;
}

struct TransportList
{
    public List<Transport> transports;
}

class Program
{
    static void Main()
    {
        TransportList transportList = GetTransportListFromFile("transports.txt");
        Route userRoute = GetUserRoute();
        Transport neededTransport = FindNeededTransport(transportList, userRoute);
        PrintTransportInfo(neededTransport);
    }

    static TransportList GetTransportListFromFile(string filename)
    {
        TransportList list = new TransportList();
        list.transports = new List<Transport>();
        
        using (StreamReader reader = new StreamReader(filename))
        {
            while (!reader.EndOfStream)
            {
                Transport transport = GetTransportInfo(reader);
                list.transports.Add(transport);
            }
        }
        
        return list;
    }

    static Transport GetTransportInfo(StreamReader reader)
    {
        string line = reader.ReadLine();
        string[] parts = line.Split(' ');
        
        Transport transport = new Transport();
        transport.name = parts[0];
        transport.range = double.Parse(parts[1]);
        transport.basePoint.x = double.Parse(parts[2]);
        transport.speed = double.Parse(parts[3]);
        
        return transport;
    }

    static Route GetUserRoute()
    {
        Route route = new Route();
        
        Console.WriteLine("Enter the info about start point.");
        route.startPoint = GetPointFromKbd();
        
        Console.WriteLine("Enter the info about end point.");
        route.endPoint = GetPointFromKbd();
        
        return route;
    }

    static Point GetPointFromKbd()
    {
        Point point = new Point();
        Console.Write("Enter the coordinate x:\n>>> ");
        point.x = double.Parse(Console.ReadLine());
        return point;
    }

    static Transport FindNeededTransport(TransportList transportList, Route route)
    {
        TransportList availableTransport = FilterAvailableTransport(transportList, route);
        Transport fastestTransport = FindFastestTransport(availableTransport, route);
        return fastestTransport;
    }

    static TransportList FilterAvailableTransport(TransportList transportList, Route route)
    {
        TransportList available = new TransportList();
        available.transports = new List<Transport>();
        
        foreach (Transport transport in transportList.transports)
        {
            double distanceToStart = CalculateDistance(transport.basePoint, route.startPoint);
            double routeDistance = CalculateDistance(route.startPoint, route.endPoint);
            double totalDistance = distanceToStart + routeDistance;
            
            if (transport.range >= totalDistance)
            {
                available.transports.Add(transport);
            }
        }
        
        return available;
    }

    static Transport FindFastestTransport(TransportList transportList, Route route)
    {
        if (transportList.transports.Count == 0)
        {
            return new Transport(); // Пустой транспорт, если нет доступных
        }
        
        Transport fastest = transportList.transports[0];
        double minTime = CalculateDeliveryTime(fastest, route);
        
        for (int i = 1; i < transportList.transports.Count; i++)
        {
            double currentTime = CalculateDeliveryTime(transportList.transports[i], route);
            if (currentTime < minTime)
            {
                minTime = currentTime;
                fastest = transportList.transports[i];
            }
        }
        
        return fastest;
    }

    static double CalculateDeliveryTime(Transport transport, Route route)
    {
        double distanceToStart = CalculateDistance(transport.basePoint, route.startPoint);
        double routeDistance = CalculateDistance(route.startPoint, route.endPoint);
        double totalDistance = distanceToStart + routeDistance;
        
        return totalDistance / transport.speed;
    }

    static double CalculateDistance(Point p1, Point p2)
    {
        return Math.Abs(p1.x - p2.x);
    }

    static void PrintTransportInfo(Transport transport)
    {
        if (transport.name == null)
        {
            Console.WriteLine("The needed transport wasn't found");
            return;
        }
        
        Console.WriteLine($"The fastest transport: {transport.name}");
        Console.WriteLine($"Range: {transport.range}");
        Console.WriteLine($"Velocity: {transport.speed}");
        Console.WriteLine($"Base point: {transport.basePoint.x}");
    }
}