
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

    // Hash Map
    private Dictionary<string, Vehicle> parkedVehicles =
        new Dictionary<string, Vehicle>();

    // Queue
    private LinkedList<Vehicle> waitingQueue =
        new LinkedList<Vehicle>();

    // Stack
    private Stack<string> recentExits =
        new Stack<string>();

    // Other information
    private Dictionary<int, ParkingSpot> allSpots =
        new Dictionary<int, ParkingSpot>();

    private List<decimal> payments =
        new List<decimal>();

    private DateTime clock = DateTime.Now;

    public ParkingGarage()
    {
        minHeap = new PriorityQueue<ParkingSpot, int>();
    }

    public void AddParkingSpot(ParkingSpot spot)
    {
        minHeap.Enqueue(spot, spot.Distance);
        allSpots[spot.SpotId] = spot;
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
        if (parkedVehicles.ContainsKey(vehicle.LicensePlate))
        {
            Console.WriteLine("Car already parked.");
            return;
        }
        foreach (Vehicle car in waitingQueue)
        {
            if (car.LicensePlate == vehicle.LicensePlate)
            {
                Console.WriteLine("Car already waiting.");
                return;
            }
        }
        if (minHeap.Count > 0)
        {
            AssignClosestSpot(vehicle);
            vehicle.EntryTime = clock;
            parkedVehicles[vehicle.LicensePlate] = vehicle;
        }
        else
        {
            AddToWaitingQueue(vehicle);
        }
    }

    public Vehicle FindVehicle(string licensePlate)
    {
        if (parkedVehicles.ContainsKey(licensePlate))
        {
            return parkedVehicles[licensePlate];
        }
        return null;
    }

    public void RemoveVehicle(string licensePlate)
    {
        Vehicle vehicle = FindVehicle(licensePlate);
        if (vehicle == null)
        {
            Console.WriteLine("Car not found.");
            return;
        }

        int minutes = (int)(clock - vehicle.EntryTime).TotalMinutes;
        int hours = (int)Math.Ceiling(minutes / 60.0);

        if (hours < 1)
            hours = 1;
        decimal payment = hours*2;

        Console.WriteLine("Car: " + licensePlate);
        Console.WriteLine("Time parked: " + minutes + " minutes");
        Console.WriteLine("Payment: $" + payment);
        string receipt = licensePlate + " - " + minutes + " minutes - $" + payment;
        SaveAction(receipt);
        payments.Add(payment);

        parkedVehicles.Remove(licensePlate);
        ParkingSpot spot = allSpots[vehicle.ParkingSpot];
        //Spot to next waiting car
        if (waitingQueue.Count > 0)
        {
            Vehicle nextCar = ProcessNextVehicle();

            nextCar.ParkingSpot = spot.SpotId;
            nextCar.EntryTime = clock;

            spot.IsAvailable = false;

            parkedVehicles[nextCar.LicensePlate] = nextCar;

            Console.WriteLine(nextCar.LicensePlate +
                              " got spot " + spot.SpotId);
        }
        else
        {
            spot.IsAvailable = true;

            minHeap.Enqueue(spot, spot.Distance);

            Console.WriteLine("Spot " + spot.SpotId + " is free.");
        }
    }
    // 3. Queue luis
    public void AddToWaitingQueue(Vehicle vehicle)
    {
        waitingQueue.AddLast(vehicle);
        Console.WriteLine(vehicle.LicensePlate + "added to waiting line.");
    }
    public Vehicle ProcessNextVehicle()
    {
        if (waitingQueue.Count == 0)
        {
            return null;
        }

        Vehicle nextCar = waitingQueue.First.Value;
        waitingQueue.RemoveFirst();
        return nextCar;
    }
    // 4. Stack luis
    public void SaveAction(string action)
    {
        recentExits.Push(action);
    }
    public void UndoLastAction()
    {
        if (recentExits.Count > 0)
        {
            string last = recentExits.Pop();

            Console.WriteLine("Removed receipt: " + last);
        }
        else
        {
            Console.WriteLine("No receipts available.");
        }
    }
    // show recent exits
    public void ShowRecentExits()
    {
        if (recentExits.Count == 0)
        {
            Console.WriteLine("No recent exits.");
            return;
        }

        Console.WriteLine("Recent exits:");

        foreach (string receipt in recentExits)
        {
            Console.WriteLine(receipt);
        }
    }
    // free spots
    public void ShowFreeSpots()
    {
        Console.WriteLine("Free spots: " + minHeap.Count);
        if (minHeap.Count > 0)
        {
            Console.WriteLine("Closest spot: " +
                              minHeap.Peek().SpotId);
        }
    }
    // Waiting cars
    public void ShowWaitingQueue()
    {
        Console.WriteLine("Cars waiting:");
        foreach (Vehicle car in waitingQueue)
        {
            Console.WriteLine(car.LicensePlate);
        }
    }
    // Advance clock
    public void AdvanceClock(int minutes)
    {
        if (minutes > 0)
        {
            clock = clock.AddMinutes(minutes);

            Console.WriteLine("Clock advanced.");
        }
        else
        {
            Console.WriteLine("Enter a positive number.");
        }
    }

    // get parked time
    public int GetMinutesParked(Vehicle vehicle)
    {
        return (int)(clock - vehicle.EntryTime).TotalMinutes;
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

    // Merge Sort for payments
    public void MergeSortPayments(decimal[] arr, int left, int right)
    {
        if (left >= right)
            return;

        int mid = (left + right) / 2;

        MergeSortPayments(arr, left, mid);
        MergeSortPayments(arr, mid + 1, right);

        decimal[] temp = new decimal[right - left + 1];

        int i = left;
        int j = mid + 1;
        int k = 0;

        while (i <= mid && j <= right)
        {
            if (arr[i] < arr[j])
                temp[k++] = arr[i++];
            else
                temp[k++] = arr[j++];
        }

        while (i <= mid)
            temp[k++] = arr[i++];

        while (j <= right)
            temp[k++] = arr[j++];

        for (i = 0; i < temp.Length; i++)
            arr[left + i] = temp[i];
    }

    // Binary Search for payments
    public int BinarySearchPayment(decimal[] arr, decimal amount)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;

            if (arr[mid] == amount)
                return mid;

            if (arr[mid] < amount)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }

    // Daily Earnings
    public void DailyEarnings()
    {
        decimal[] sorted = payments.ToArray();

        MergeSortPayments(sorted, 0, sorted.Length - 1);

        decimal total = 0;

        Console.WriteLine("Payments:");

        foreach (decimal payment in sorted)
        {
            Console.WriteLine("$" + payment);
            total += payment;
        }

        Console.WriteLine("Total earnings: $" + total);

        Console.Write("Payment to search: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        int result = BinarySearchPayment(sorted, amount);

        if (result != -1)
            Console.WriteLine("Payment found.");
        else
            Console.WriteLine("Payment not found.");
    }
}

// MAIN PROGRAM
public class Program
{
    public static void Main()
    {
        ParkingGarage garage = new ParkingGarage();

        Console.Write("Number of parking spots: ");
        int totalSpots = int.Parse(Console.ReadLine());

        for (int i = 1; i <= totalSpots; i++)
        {
            garage.AddParkingSpot(new ParkingSpot(i, i));
        }
        while (true)
        {
            Console.WriteLine("\n--- PARKING GARAGE ---");
            Console.WriteLine("1. Car arrives");
            Console.WriteLine("2. Car leaves");
            Console.WriteLine("3. Find car");
            Console.WriteLine("4. Show free spots");
            Console.WriteLine("5. Gate line");
            Console.WriteLine("6. Recent exits");
            Console.WriteLine("7. Advance clock");
            Console.WriteLine("8. Daily earnings");
            Console.WriteLine("0. Exit");

            Console.Write("Choose: ");
            int option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 1:
                    Console.Write("License plate: ");
                    string newPlate = Console.ReadLine();

                    Vehicle newCar = new Vehicle(newPlate, DateTime.Now);

                    garage.ParkVehicle(newCar);
                    break;

                case 2:
                    Console.Write("License plate: ");
                    string leavingPlate = Console.ReadLine();

                    garage.RemoveVehicle(leavingPlate);
                    break;

                case 3:
                    Console.Write("License plate: ");
                    string searchPlate = Console.ReadLine();

                    Vehicle foundCar = garage.FindVehicle(searchPlate);

                    if (foundCar != null)
                    {
                        Console.WriteLine("Spot: " + foundCar.ParkingSpot);

                        Console.WriteLine("Time parked: " +
                            garage.GetMinutesParked(foundCar) +
                            " minutes");
                    }
                    else
                    {
                        Console.WriteLine("Car not found.");
                    }
                    break;

                case 4:
                    garage.ShowFreeSpots();
                    break;

                case 5:
                    garage.ShowWaitingQueue();
                    break;

                case 6:
                    garage.ShowRecentExits();
                    break;

                case 7:
                    Console.Write("Minutes to advance: ");
                    int minutes = int.Parse(Console.ReadLine());

                    garage.AdvanceClock(minutes);
                    break;

                case 8:
                    garage.DailyEarnings();
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
