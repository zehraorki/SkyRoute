using System;
using System.Collections.Generic;
using SkyRoute.Models;
namespace SkyRoute.Algorithms;

public class FlightSorter
{
    private int CompareFlights(Flight a, Flight b, string sortBy, bool ascending)
    {
        sortBy = sortBy.Trim().ToLowerInvariant();
        int result;
        switch (sortBy)
        {
            case "price":
                result = a.Price.CompareTo(b.Price);
                break;
            case "duration":
                result = a.DurationMinutes.CompareTo(b.DurationMinutes);
                break;
            case "departure":
                result = a.DepartureTime.CompareTo(b.DepartureTime);
                break;
            case "airline":
                result = string.Compare(a.FlightNumber,b.FlightNumber, StringComparison.OrdinalIgnoreCase);
                break;
            default:
                result=a.Price.CompareTo(b.Price);
                break;
        }
        return ascending ? result : -result;
    }
    public List<Flight> MergeSort(List<Flight> flights, string sortBy = "price", bool ascending = true)
    {
        if (flights.Count <= 1) return flights;
        int mid = (flights.Count / 2);
        List<Flight> left = flights.GetRange(0, mid);
        List<Flight> right = flights.GetRange(mid, flights.Count - mid);
        left = MergeSort(left, sortBy, ascending);
        right = MergeSort(right, sortBy, ascending);
        
        return Merge(left, right, sortBy, ascending);
    }
    private List<Flight> Merge(List<Flight> left, List<Flight> right, string sortBy, bool ascending)
    {
        var merged = new List<Flight>(left.Count+right.Count);
        int i = 0, j = 0;
        while (i < left.Count && j < right.Count)
        {
            if (CompareFlights(left[i], right[j], sortBy, ascending) <= 0)
            {
                merged.Add(left[i]);
                i++;
            }
            else
            {
                merged.Add(right[j]);
                j++;
            }
        }

        while (i < left.Count)
        {
            merged.Add(left[i]);
            i++;
        }

        while (j < right.Count)
        {
            merged.Add(right[j]);
            j++;
        }
        return merged;
    }
    
    public List<Flight> QuickSort(List<Flight> flights, string sortBy = "price", bool ascending = true)
    {
        var copy = new List<Flight>(flights);
        if(copy.Count>1) QuickSortRecursive(copy, 0, copy.Count-1, sortBy, ascending);
        return copy;
    }
    private void QuickSortRecursive(List<Flight> list, int low, int high, string sortBy, bool ascending)
    {
        if (low < high)
        {
            int pivotIndex = Partition(list, low, high, sortBy, ascending);
            QuickSortRecursive(list,low, pivotIndex - 1,sortBy, ascending);
            QuickSortRecursive(list, pivotIndex + 1, high, sortBy, ascending);
        }
    }
    private int Partition(List<Flight> list, int low, int high, string sortBy, bool ascending)
    {
        Flight pivot = list[high];
        int i = low - 1;
        for (int j = low; j < high; j++)
        {
            if (CompareFlights(list[j], pivot, sortBy, ascending) <= 0)
            {
                i++;
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
        (list[i+1], list[high]) = (list[high], list[i+1]);
        return i + 1;
    }
    public List<T> MergeSort<T>(List<T> items, Comparison<T> comparison)
    {
        if (items.Count <= 1) return new List<T>(items);
        int mid = items.Count / 2;
        var left = MergeSort(items.GetRange(0, mid), comparison);
        var right = MergeSort(items.GetRange(mid, items.Count - mid), comparison);

        var merged = new List<T>(items.Count);
        int i = 0, j = 0;
        while (i < left.Count && j < right.Count)
        {
            if (comparison(left[i], right[j]) <= 0)
                merged.Add(left[i++]);
            else
                merged.Add(right[j++]);
        }
        while (i < left.Count) merged.Add(left[i++]);
        while (j < right.Count) merged.Add(right[j++]);
        return merged;
    }
    public List<T> QuickSort<T>(List<T> items, Comparison<T> comparison)
    {
        var copy = new List<T>(items);
        if (copy.Count > 1) QuickSortGeneric(copy, 0, copy.Count - 1, comparison);
        return copy;
    }

    private void QuickSortGeneric<T>(List<T> list, int low, int high, Comparison<T> comparison)
    {
        if (low < high)
        {
            T pivot = list[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (comparison(list[j], pivot) <= 0)
                {
                    i++;
                    (list[i], list[j]) = (list[j], list[i]);
                }
            }
            (list[i + 1], list[high]) = (list[high], list[i + 1]);
            int pivotIndex = i + 1;

            QuickSortGeneric(list, low, pivotIndex - 1, comparison);
            QuickSortGeneric(list, pivotIndex + 1, high, comparison);
        }
    }

    public List<T> HeapSort<T>(List<T> items, Comparison<T> comparison)
    {
        var copy = new List<T>(items);
        int n = copy.Count;

        for (int i = n / 2 - 1; i >= 0; i--)
            Heapify(copy, n, i, comparison);

        for (int i = n - 1; i > 0; i--)
        {
            (copy[0], copy[i]) = (copy[i], copy[0]);
            Heapify(copy, i, 0, comparison);
        }
        return copy;
    }

    private void Heapify<T>(List<T> list, int n, int i, Comparison<T> comparison)
    {
        int largest = i;
        int left = 2 * i + 1;
        int right = 2 * i + 2;

        if (left < n && comparison(list[left], list[largest]) > 0)
            largest = left;

        if (right < n && comparison(list[right], list[largest]) > 0)
            largest = right;

        if (largest != i)
        {
            (list[i], list[largest]) = (list[largest], list[i]);
            Heapify(list, n, largest, comparison);
        }
    }
}