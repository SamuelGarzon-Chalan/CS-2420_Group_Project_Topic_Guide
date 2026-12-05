using System;
using System.Collections.Generic;

public class ParkingSpot
{
    public int SpotId { get; set; }
    public int Distance { get; set; }
    public bool IsAvailable { get; set; }

    public ParkingSpot(int spotId, int distance)
    {
        SpotId = spotId;
        Distance = distance;
        IsAvailable = true;
    }
}
public class Vehicle
{
    public string LicensePlate { get; set; }
    public DateTime EntryTime { get; set; }
    public int ParkingSpot { get; set; }

    public Vehicle(string licensePlate, DateTime entryTime)
    {
        LicensePlate = licensePlate;
        EntryTime = entryTime;
        ParkingSpot = -1;
    }
}

public class ParkingGarage
{
    private PriorityQueue<ParkingSpot, int> minHeap;
    public ParkingGarage()
    {
        minHeap = new PriorityQueue<ParkingSpot, int>();
    }
    public void AddParkingSpot(ParkingSpot spot)
{
    minHeap.Enqueue(spot, spot.Distance);
}
    // 1. Min Heap samuel
    public void AssignClosestSpot(Vehicle vehicle)
    {
        if (minHeap.Count == 0)
        {
            Console.WriteLine("No parking spots available.");
            return;
        }

        ParkingSpot closestSpot = minHeap.Dequeue();

        closestSpot.IsAvailable = false;

        vehicle.ParkingSpot = closestSpot.SpotId;

        Console.WriteLine(
            $"Vehicle {vehicle.LicensePlate} assigned to spot {closestSpot.SpotId}"
        );
    }

    // 2. Hash Map luis
    public void ParkVehicle(Vehicle vehicle)
    {

    }

    public Vehicle FindVehicle(string licensePlate)
    {
        return null;
    }

    public void RemoveVehicle(string licensePlate)
    {

    }

    // 3. Queue luis
    public void AddToWaitingQueue(Vehicle vehicle)
    {

    }

    public Vehicle ProcessNextVehicle()
    {
        return null;
    }

    // 4. Stack luis 
    public void SaveAction(string action)
    {

    }

    public void UndoLastAction()
    {

    }

    // 5. Merge Sort samuel
    public void MergeSort(Vehicle[] vehicles, int left, int right)
    {
        if (left >= right)
        {
            return;
        }

        int mid = left + (right - left) / 2;

        MergeSort(vehicles, left, mid);
        MergeSort(vehicles, mid + 1, right);

        Merge(vehicles, left, mid, right);
    }

    private void Merge(Vehicle[] vehicles, int left, int mid, int right)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;

        Vehicle[] leftArray = new Vehicle[n1];
        Vehicle[] rightArray = new Vehicle[n2];

        for (int i = 0; i < n1; i++)
        {
            leftArray[i] = vehicles[left + i];
        }

        for (int j = 0; j < n2; j++)
        {
            rightArray[j] = vehicles[mid + 1 + j];
        }

        int a = 0;
        int b = 0;
        int k = left;

        while (a < n1 && b < n2)
        {
            if (string.Compare(
                leftArray[a].LicensePlate,
                rightArray[b].LicensePlate,
                StringComparison.OrdinalIgnoreCase) <= 0)
            {
                vehicles[k] = leftArray[a];
                a++;
            }
            else
            {
                vehicles[k] = rightArray[b];
                b++;
            }

            k++;
        }

        while (a < n1)
        {
            vehicles[k] = leftArray[a];
            a++;
            k++;
        }

        while (b < n2)
        {
            vehicles[k] = rightArray[b];
            b++;
            k++;
        }
    }

    // 6. Binary Search samuel
    public int BinarySearch(Vehicle[] vehicles, string licensePlate)
    {
        int left = 0;
        int right = vehicles.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            int comparison = string.Compare(
                vehicles[mid].LicensePlate,
                licensePlate,
                StringComparison.OrdinalIgnoreCase
            );

            if (comparison == 0)
            {
                return mid;
            }
            else if (comparison < 0)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return -1;
    }

    public class Program
    {
        public static void Main()
        {
            ParkingGarage garage = new ParkingGarage();


            garage.AddParkingSpot(new ParkingSpot(1, 20));
            garage.AddParkingSpot(new ParkingSpot(2, 5));
            garage.AddParkingSpot(new ParkingSpot(3, 10));

            Vehicle car1 = new Vehicle("XYZ123", DateTime.Now);
            Vehicle car2 = new Vehicle("ABC456", DateTime.Now);
            Vehicle car3 = new Vehicle("DEF789", DateTime.Now);

            garage.AssignClosestSpot(car1);
            garage.AssignClosestSpot(car2);


            Vehicle[] vehicles = { car1, car2, car3 };

            garage.MergeSort(vehicles, 0, vehicles.Length - 1);

            Console.WriteLine("\nSorted Vehicles:");

            foreach (Vehicle vehicle in vehicles)
            {
                Console.WriteLine(vehicle.LicensePlate);
            }


            int index = garage.BinarySearch(vehicles, "ABC456");

            Console.WriteLine($"\nVehicle found at index: {index}");
        }
    }

}



