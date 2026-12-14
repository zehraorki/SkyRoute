using Microsoft.AspNetCore.Mvc;
using SkyRoute.Models;
using SkyRoute.Services;

namespace SkyRoute.Controllers;

public class BookingController : Controller
{
    private readonly FlightDataService _flightService;

    public BookingController(FlightDataService flightService)
    {
        _flightService = flightService;
    }
    [HttpGet]
    public IActionResult SelectSeat(string flightNumber)
    {
        if (string.IsNullOrWhiteSpace(flightNumber)) return RedirectToAction("Index", "Home");
        string normalized = flightNumber.Trim().ToUpperInvariant();

        Flight? flight;
        int waitlistCount;
        lock (_flightService.SyncRoot)
        {
            flight = _flightService.Graph.GetAllFlights()
                .FirstOrDefault(f => f.FlightNumber.Equals(normalized, StringComparison.OrdinalIgnoreCase));

            if (flight == null) return RedirectToAction("Index", "Home");

            waitlistCount = _flightService.GetWaitlist(normalized).Count;
        }

        ViewBag.WaitlistCount = waitlistCount;
        ViewBag.UndoCount = _flightService.UndoStack.Count;
        ViewBag.RedoCount = _flightService.RedoStack.Count;
        return View(flight);
    }
    private string? AssignSeatToNextInQueue(Flight flight, int seatIndex)
    {
        var queue = _flightService.GetWaitlist(flight.FlightNumber);
        if (queue.IsEmpty) return null;

        var nextInLine = queue.Dequeue();
        int seatNo = seatIndex + 1;
        flight.SeatMap[seatIndex] = true;
        nextInLine.SeatNumbers = new List<string> { seatNo.ToString() };
        nextInLine.IsPaid = true;
        nextInLine.TotalAmount = flight.Price;

        _flightService.TicketTree.Insert(new Ticket
        {
            TicketNumber = _flightService.GenerateNextTicketNumber(),
            PnrCode = nextInLine.PnrCode,
            Passenger = new Passenger { NationalId = nextInLine.PassengerNationalIds[0] },
            SeatNumbers = new List<string>(nextInLine.SeatNumbers),
            Flights = new List<Flight> { flight },
            TotalPrice = flight.Price,
            IssuedDate = DateTime.Now
        });

        return $"{seatNo} numaralı koltuk bekleme listesindeki {nextInLine.PassengerNationalIds[0]} yolcusuna atandı (PNR: {nextInLine.PnrCode}).";
    }
    [HttpPost]
    public IActionResult ConfirmBooking(string flightNumber, int seatIndex, string passengerId)
    {
        if (string.IsNullOrWhiteSpace(flightNumber) || string.IsNullOrWhiteSpace(passengerId))
        {
            TempData["Error"] = "Lütfen uçuş ve yolcu bilgilerini eksiksiz girin.";
            return RedirectToAction("Index", "Home");
        }

        string normalizedFlight = flightNumber.Trim().ToUpperInvariant();
        string normalizedPassenger = passengerId.Trim();

        lock (_flightService.SyncRoot)
        {
            var selectedFlight = _flightService.Graph.GetAllFlights()
                .FirstOrDefault(f => f.FlightNumber.Equals(normalizedFlight, StringComparison.OrdinalIgnoreCase));

            if (selectedFlight == null) return RedirectToAction("Index", "Home");

            if (seatIndex < 0 || seatIndex >= selectedFlight.SeatMap.Length || selectedFlight.SeatMap[seatIndex])
            {
                TempData["Error"] = "Seçilen koltuk geçersiz veya dolu!";
                return RedirectToAction("SelectSeat", new { flightNumber = normalizedFlight });
            }

            selectedFlight.SeatMap[seatIndex] = true;
            string pnr = _flightService.GenerateNextPnr();
            string ticketNo = _flightService.GenerateNextTicketNumber();
            string seatLabel = (seatIndex + 1).ToString();

            var reservation = new Reservation
            {
                PnrCode = pnr,
                PassengerNationalIds = new List<string> { normalizedPassenger },
                FlightNumbers = new List<string> { selectedFlight.FlightNumber },
                ReservationDate = DateTime.Now,
                SeatNumbers = new List<string> { seatLabel },
                IsPaid = true,
                TotalAmount = selectedFlight.Price
            };

            var ticket = new Ticket
            {
                TicketNumber = ticketNo,
                PnrCode = pnr,
                Passenger = new Passenger { NationalId = normalizedPassenger },
                SeatNumbers = new List<string> { seatLabel },
                Flights = new List<Flight> { selectedFlight },
                TotalPrice = selectedFlight.Price,
                IssuedDate = DateTime.Now
            };

            _flightService.TicketTree.Insert(ticket);
            _flightService.UndoStack.Push(reservation);
            _flightService.RedoStack.Clear();
            _flightService.SaveToJson();
            TempData["Success"] = $"Bilet Oluşturuldu! PNR: {pnr}";
        }

        return RedirectToAction("SelectSeat", new { flightNumber = normalizedFlight });
    }
    [HttpPost]
    public IActionResult Undo(string flightNumber)
    {
        lock (_flightService.SyncRoot)
        {
            if (_flightService.UndoStack.IsEmpty)
            {
                TempData["Error"] = "Geri alınacak işlem bulunamadı!";
                return RedirectToAction("SelectSeat", new { flightNumber });
            }

            var lastReservation = _flightService.UndoStack.Pop();
            string targetFlightNumber = lastReservation.FlightNumbers[0];

            if (_flightService.TicketTree.Search(lastReservation.PnrCode) == null)
            {
                TempData["Error"] = $"{lastReservation.PnrCode} daha önce iptal edildiği için yığından çıkarıldı.";
                return RedirectToAction("SelectSeat", new { flightNumber = targetFlightNumber });
            }

            _flightService.RedoStack.Push(lastReservation);

            var selectedFlight = _flightService.Graph.GetAllFlights()
                .FirstOrDefault(f => f.FlightNumber.Equals(targetFlightNumber, StringComparison.OrdinalIgnoreCase));

            if (selectedFlight != null && int.TryParse(lastReservation.SeatNumbers[0], out int seatNo))
            {
                int seatIndex = seatNo - 1;
                selectedFlight.SeatMap[seatIndex] = false;
                _flightService.TicketTree.Delete(lastReservation.PnrCode);

                string? assignMsg = AssignSeatToNextInQueue(selectedFlight, seatIndex);
                _flightService.SaveToJson();
                if (assignMsg != null)
                {
                    TempData["Success"] = $"İşlem geri alındı ve boşalan {assignMsg}";
                    return RedirectToAction("SelectSeat", new { flightNumber = targetFlightNumber });
                }
            }

            TempData["Success"] = $"İşlem geri alındı (PNR: {lastReservation.PnrCode}).";
            return RedirectToAction("SelectSeat", new { flightNumber = targetFlightNumber });
        }
    }
    [HttpPost]
    public IActionResult Redo(string flightNumber)
    {
        lock (_flightService.SyncRoot)
        {
            if (_flightService.RedoStack.IsEmpty)
            {
                TempData["Error"] = "İleri alınacak işlem bulunamadı!";
                return RedirectToAction("SelectSeat", new { flightNumber });
            }

            var reservation = _flightService.RedoStack.Pop();
            string targetFlightNumber = reservation.FlightNumbers[0];

            var selectedFlight = _flightService.Graph.GetAllFlights()
                .FirstOrDefault(f => f.FlightNumber.Equals(targetFlightNumber, StringComparison.OrdinalIgnoreCase));

            if (selectedFlight != null && int.TryParse(reservation.SeatNumbers[0], out int seatNo))
            {
                int seatIndex = seatNo - 1;
                if (selectedFlight.SeatMap[seatIndex])
                {
                    TempData["Error"] = $"Koltuk {seatNo} şu an dolu olduğu için işlem ileri alınamadı!";
                    return RedirectToAction("SelectSeat", new { flightNumber = targetFlightNumber });
                }

                selectedFlight.SeatMap[seatIndex] = true;
                _flightService.UndoStack.Push(reservation);

                _flightService.TicketTree.Insert(new Ticket
                {
                    TicketNumber = _flightService.GenerateNextTicketNumber(),
                    PnrCode = reservation.PnrCode,
                    Passenger = new Passenger { NationalId = reservation.PassengerNationalIds[0] },
                    SeatNumbers = new List<string>(reservation.SeatNumbers),
                    Flights = new List<Flight> { selectedFlight },
                    TotalPrice = reservation.TotalAmount,
                    IssuedDate = DateTime.Now
                });
                _flightService.SaveToJson();
            }

            TempData["Success"] = $"İşlem tekrar uygulandı (PNR: {reservation.PnrCode}).";
            return RedirectToAction("SelectSeat", new { flightNumber = targetFlightNumber });
        }
    }
    [HttpPost]
    public IActionResult JoinWaitList(string flightNumber, string passengerId)
    {
        if (string.IsNullOrWhiteSpace(flightNumber) || string.IsNullOrWhiteSpace(passengerId))
        {
            TempData["Error"] = "Lütfen yolcu bilgisini eksiksiz girin.";
            return RedirectToAction("SelectSeat", new { flightNumber });
        }

        string normalizedFlight = flightNumber.Trim().ToUpperInvariant();

        lock (_flightService.SyncRoot)
        {
            var selectedFlight = _flightService.Graph.GetAllFlights()
                .FirstOrDefault(f => f.FlightNumber.Equals(normalizedFlight, StringComparison.OrdinalIgnoreCase));
            if (selectedFlight == null)
            {
                TempData["Error"] = "Belirtilen uçuş bulunamadı!";
                return RedirectToAction("Index", "Home");
            }

            if (selectedFlight != null && selectedFlight.SeatMap.Any(seat => !seat))
            {
                TempData["Error"] = "Uçuşta hâlâ boş koltuk bulunmaktadır; doğrudan koltuk seçebilirsiniz.";
                return RedirectToAction("SelectSeat", new { flightNumber = normalizedFlight });
            }

            var reservation = new Reservation
            {
                PnrCode = _flightService.GenerateNextPnr(),
                PassengerNationalIds = new List<string> { passengerId.Trim() },
                FlightNumbers = new List<string> { normalizedFlight },
                ReservationDate = DateTime.Now,
                IsPaid = false
            };

            var queue = _flightService.GetWaitlist(normalizedFlight);
            queue.Enqueue(reservation);
            TempData["Success"] = $"Uçuş dolu olduğu için bekleme listesine eklendiniz! PNR: {reservation.PnrCode}, Sıra No: {queue.Count}";
        }

        return RedirectToAction("SelectSeat", new { flightNumber = normalizedFlight });
    }
    [HttpGet]
    public IActionResult Lookup(string? pnr)
    {
        if (string.IsNullOrWhiteSpace(pnr)) return View((Ticket?)null);

        string normalizedPnr = pnr.Trim().ToUpperInvariant();
        var ticket = _flightService.TicketTree.Search(normalizedPnr);
        if (ticket == null)
        {
            TempData["Error"] = $"{normalizedPnr} koduna ait aktif bir rezervasyon bulunamadı.";
        }

        return View(ticket);
    }
    [HttpPost]
    public IActionResult Cancel(string pnr)
    {
        if (string.IsNullOrWhiteSpace(pnr)) return RedirectToAction("Lookup");
        string normalizedPnr = pnr.Trim().ToUpperInvariant();

        lock (_flightService.SyncRoot)
        {
            var ticket = _flightService.TicketTree.Search(normalizedPnr);
            if (ticket == null)
            {
                TempData["Error"] = "İptal edilecek bilet bulunamadı.";
                return RedirectToAction("Lookup");
            }

            _flightService.TicketTree.Delete(ticket.PnrCode);

            var flight = ticket.Flights.FirstOrDefault();
            if (flight != null && int.TryParse(ticket.SeatNumbers.FirstOrDefault(), out int seatNo))
            {
                int seatIndex = seatNo - 1;
                flight.SeatMap[seatIndex] = false;

                string? assignMsg = AssignSeatToNextInQueue(flight, seatIndex);
                _flightService.SaveToJson();
                if (assignMsg != null)
                {
                    TempData["Success"] = $"{ticket.PnrCode} iptal edildi. Boşalan {assignMsg}";
                    return RedirectToAction("Lookup");
                }
            }
            else
            {
                _flightService.SaveToJson();
            }

            TempData["Success"] = $"{ticket.PnrCode} numaralı rezervasyon iptal edildi ve AVL ağacından silindi.";
        }

        return RedirectToAction("Lookup");
    }
}