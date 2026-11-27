using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    [Serializable]
    public class Payment
    {
        string billNumber;
        string guestID;
        string source;
        string status;
        double amount;
        public Payment(string billNumber, string guestID, string source, string status, double amount)
        {
            this.billNumber = billNumber;
            this.guestID = guestID;
            this.source = source;
            this.status = status;
            this.amount = amount;
        }
        public override bool Equals(object o)
        {
            if (o == null) return false;
            if (this.GetType() != o.GetType()) return false;

            Payment other = (Payment)o;
            return this.billNumber == other.billNumber &&
                   this.guestID == other.guestID &&
                   this.source == other.source &&
                   this.status == other.status &&
                   this.amount == other.amount;
        }

        public string getBillNumber()
        {
            return this.billNumber;
        }
        public string getguestID()
        {
            return this.guestID;
        }
        public string getSource()
        {
            return this.source;
        }
        public string getStatus()
        {
            return this.status;
        }
        public double getAmount()
        {
            return this.amount;
        }
        public void setStatus(string status)
        {
            this.status = status;
        }

    }
    [Serializable]
    public class Service
    {
        string ID;
        string guestID;
        string description;
        string notes;
        public Service(string iD, string guestID, string description, string notes)
        {
            ID = iD;
            this.guestID = guestID;
            this.description = description;
            this.notes = notes;
        }

        public string getID() { return ID; }
        public string getGuestID() { return guestID; }
        public string getDescription() { return description; }
        public string getNotes() { return notes; }
        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (this.GetType() != obj.GetType()) return false;
            Service other = (Service)obj;
            return
                this.guestID == other.guestID &&
                this.ID == other.ID &&
                this.description == other.description &&
                this.notes == other.notes;
        }
    }
    [Serializable]
    public class Room
    {
        private string number;
        private string type;
        private double price;
        private bool availability;

        public Room(string no, string type, double price, bool availability)
        {
            this.number = no;
            this.type = type;
            this.price = price;
            this.availability = availability;
        }

        public string getType()
        {
            return type;
        }
        public string getNumber()
        {
            return this.number;
        }

        public double getPrice()
        {
            return this.price;
        }

        public bool isAvailabile()
        {
            return this.availability;
        }

        public void setAvailability(bool availability)
        {
            this.availability = availability;
        }
        public void Update(string newType, double newPrice)
        {
            this.type = newType;
            this.price = newPrice;
        }

        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (obj.GetType() != this.GetType()) return false;
            Room r = (Room)obj;
            return (this.number == r.number && this.type == r.type && this.price == r.price && this.availability == r.availability);

        }
    }
    [Serializable]
    public class Reservation
    {
        private string ID;
        private string roomNo;
        private string guestID;
        private DateTime checkInDate;
        private DateTime checkOutDate;
        private string status;
        private string meals;

        public Reservation(string iD, string roomNo, string guestID, DateTime checkInDate, DateTime checkOutDate, string status, string meals)
        {
            ID = iD;
            this.roomNo = roomNo;
            this.guestID = guestID;
            this.checkInDate = checkInDate;
            this.checkOutDate = checkOutDate;
            this.status = status;
            this.meals = meals;
        }

        public string getID()
        {
            return ID;
        }

        public string getRoomNO()
        {
            return roomNo;
        }
        public string getGuestID()
        {
            return guestID;
        }
        public DateTime getCheckInDate()
        {
            return checkInDate;
        }
        public DateTime getCheckOutDate()
        {
            return checkOutDate;
        }
        public string getStatus()
        {
            return status;
        }

        public string getMeals()
        {
            return meals;
        }

        public void setStatus(string status)
        {
            this.status = status;
        }
        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (obj.GetType() != this.GetType()) return false;
            Reservation r = (Reservation)obj;
            return (this.ID == r.ID && this.roomNo == r.roomNo && this.guestID == r.guestID && this.checkInDate == r.checkInDate && this.checkOutDate == r.checkOutDate && this.status == r.status && this.meals == r.meals);
        }
    }
    [Serializable]
    public class Guest
    {
        private string nationalID;
        private string name;
        private string password;
        private string phoneNO;
        private double bankBalance;

        public Guest(string nationalID, string name, string password, string phoneNO, double bankBalance)
        {
            this.nationalID = nationalID;
            this.name = name;
            this.password = password;
            this.phoneNO = phoneNO;
            this.bankBalance = bankBalance;
        }
        public string getID()
        {
            return this.nationalID;
        }
        public string GetName()
        {
            return name;
        }
        public string GetPassword()
        {
            return password;
        }
        public string GetPhoneNO()
        {
            return phoneNO;
        }
        public double GetBankBalance()
        {
            return bankBalance;
        }
        public bool verifyPassword(string pass)
        {
            return password == pass;
        }
        public void UpdateBankBalance(double bankBalance)
        {
            this.bankBalance = bankBalance;
        }
        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (this.GetType() != obj.GetType()) return false;

            Guest other = (Guest)obj;

            return this.nationalID == other.nationalID &&
                   this.name == other.name &&
                   this.password == other.password &&
                   this.phoneNO == other.phoneNO &&
                   this.bankBalance == other.bankBalance;
        }
    }
    [Serializable]
    class Report
    {
        private double roomReservation;
        private double carRental;
        private double kidsZone;

        public Report(double roomReservatino, double carRental, double kidsZone)
        {
            this.roomReservation = roomReservatino;
            this.carRental = carRental;
            this.kidsZone = kidsZone;
        }
        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (this.GetType() != obj.GetType()) return false;

            Report other = (Report)obj;

            return this.roomReservation == other.roomReservation &&
                   this.carRental == other.carRental &&
                   this.kidsZone == other.kidsZone;
        }
    }
    [Serializable]
    public class Manager
    {
        private string ID;
        private string password;

        public Manager(string ID, string password)
        {
            this.ID = ID;
            this.password = password;
        }
    }
    public class HotelSystem
    {
        public List<Guest> Guests { get; set; } = new List<Guest>();
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
        public List<Service> Services { get; set; } = new List<Service>();
        public List<Payment> Payments { get; set; } = new List<Payment>();
        public List<Room> Rooms { get; set; } = new List<Room>();

        public HotelSystem()
        {
            if (File.Exists("guests.txt"))
            { LoadGuests(); }
            else
            {
                Guests.Add(new Guest("12345", "Omar", "11", "05215", 450));
                Guests.Add(new Guest("12546", "Khaled", "22", "01459", 550));
                Guests.Add(new Guest("16556", "Salma", "33", "04122", 660));
                Guests.Add(new Guest("18730", "Ahmad", "44", "02250", 720));
                StoreGuests();
            }
            if (File.Exists("reservations.txt")) LoadReservations();
            if (File.Exists("services.txt")) LoadServices();
            if (File.Exists("payments.txt")) LoadPayments();
            if (File.Exists("rooms.txt"))
            { LoadRooms(); }
            else
            {
                Rooms.Add(new Room("442", "single", 25.0, true));
                Rooms.Add(new Room("102", "double", 30.0, true));
                Rooms.Add(new Room("506", "double", 32.0, false));
                Rooms.Add(new Room("702", "suite", 40.0, true));
                Rooms.Add(new Room("333", "double", 34.0, true));
                StoreRooms();
            }
        }
        public Manager managerLogin()
        {
            Console.WriteLine("Enter ID:");
            string id = Console.ReadLine();
            Console.WriteLine("Enter password:");
            string pd = Console.ReadLine();
            while (id != "m2024" || pd != "00")
            {
                Console.WriteLine("Your Login Information is incorrect...Please Try Again");
                Console.WriteLine("Enter ID:");
                id = Console.ReadLine();
                Console.WriteLine("Enter password:");
                pd = Console.ReadLine();
            }
            return new Manager("m2024", "00");
        }
        public Guest Guestlogin(string username, string pass)
        {
            Guest gt = Guests.Find(g => g.getID() == username);
            if (gt != null)
            {
                if (gt.verifyPassword(pass))
                    return gt;
            }
            return null;
        }
        public void ViewAll(string dataType)
        {
            switch (dataType)
            {
                case "Guests":
                    Console.WriteLine("Guests:");
                    foreach (var guest in Guests)
                    {
                        Console.WriteLine($"National ID: {guest.getID()}, Name: {guest.GetName()}, Password: {guest.GetPassword()}, Phone: {guest.GetPhoneNO()}, Balance: {guest.GetBankBalance()}");
                    }
                    break;

                case "Rooms":
                    Console.WriteLine("Rooms:");
                    foreach (var room in Rooms)
                    {
                        Console.WriteLine($"Number: {room.getNumber()}, Type: {room.getType()}, Price: {room.getPrice()}, Availability: {room.isAvailabile()}");
                    }
                    break;

                case "Reservations":
                    Console.WriteLine("Reservations:");
                    foreach (var reservation in Reservations)
                    {
                        Console.WriteLine($"ID: {reservation.getID()}, Room No: {reservation.getRoomNO()}, Guest ID: {reservation.getGuestID()}, Check-in: {reservation.getCheckInDate()}, Check-out: {reservation.getCheckOutDate()}, Status: {reservation.getStatus()}, Meals: {reservation.getMeals()}");
                    }
                    break;

                case "Services":
                    Console.WriteLine("Services:");
                    foreach (var service in Services)
                    {
                        Console.WriteLine($"ID: {service.getID()}, Guest ID: {service.getGuestID()}, Description: {service.getDescription()}, Notes: {service.getNotes()}");

                    }
                    break;

                case "Payments":
                    Console.WriteLine("Payments:");
                    foreach (var payment in Payments)
                    {
                        Console.WriteLine($"Bill Number: {payment.getBillNumber()}, Guest ID: {payment.getguestID()}, Source: {payment.getSource()}, Amount: {payment.getAmount()}, Status: {payment.getStatus()}");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid data type. Please choose from Guests, Rooms, Reservations, Services, or Payments.");
                    break;
            }
        }
        public void CheckIn(Guest guest)
        {

            var confirmedReservation = Reservations
                .Where(r => r.getGuestID() == guest.getID() && r.getStatus() == "confirmed")
                .ToList();

            if (confirmedReservation.Count == 0)
            {
                Console.WriteLine("You have no confirmed reservation.");
                return;
            }

            Console.WriteLine("Confirmed Reservation:");
            foreach (var res in confirmedReservation)
            {
                Console.WriteLine($"Reservation Number: {res.getID()}");
            }

            Console.WriteLine("Enter Reservation ID:");
            string id = Console.ReadLine();
            Reservation reservation = confirmedReservation.Find(r => r.getID() == id);
            if (reservation != null)
            {
                reservation.setStatus("checked-in");
                StoreReservations();
                Console.WriteLine("Checked in for reservation ID: " + id);
            }
            else
            {
                Console.WriteLine("Cannot check in. Reservation not found.");
            }
        }
        public void CheckOut(Guest guest)
        {
            var inReservation = Reservations
                .Where(r => r.getGuestID() == guest.getID() && r.getStatus() == "checked-in")
                .ToList();


            if (inReservation.Count == 0)
            {
                Console.WriteLine("You have no checked in reservation.");
                return;
            }

            Console.WriteLine("Checked In Reservation:");
            foreach (var res in inReservation)
            {
                Console.WriteLine($"Reservation Number: {res.getID()}");
            }

            Console.WriteLine("Enter Reservation ID:");
            string id = Console.ReadLine();
            Reservation reservation = inReservation.Find(r => r.getID() == id);
            if (reservation != null)
            {
                reservation.setStatus("checked-out");
                StoreReservations();
                Room room = Rooms.Find(r => r.getNumber() == reservation.getRoomNO());
                room.setAvailability(true);
                StoreRooms();
                Console.WriteLine("Checked out for reservation ID: " + id);

            }
            else
            {
                Console.WriteLine("Cannot check out. Reservation not found.");
            }
        }
        public void UpdateRoom()
        {
            var availableRooms = Rooms.Where(r => r.isAvailabile()).ToList();

            if (availableRooms.Count == 0)
            {
                Console.WriteLine("No available rooms at the moment.");
                return;
            }

            Console.WriteLine("Available Rooms:");
            foreach (var room in availableRooms)
            {
                Console.WriteLine($"Room Number: {room.getNumber()}, Type: {room.getType()}, Price: {room.getPrice()}");
            }

            Room roomToUpdate = null;
            string inputRoomNumber = "";
            while (true)
            {
                Console.WriteLine("Enter the room number you'd like to update: ");
                inputRoomNumber = Console.ReadLine();

                roomToUpdate = availableRooms.Find(r => r.getNumber() == inputRoomNumber);

                if (roomToUpdate == null)
                {
                    Console.WriteLine("Room not found. Please enter a valid room number.");
                }
                else
                {
                    break;
                }
            }



            string roomType = "";
            while (true)
            {
                Console.WriteLine("Enter the room type (single, double, suite): ");
                roomType = Console.ReadLine().ToLower();

                if (roomType == "single" || roomType == "double" || roomType == "suite")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid room type. Please enter 'single', 'double', or 'suite'.");
                }
            }

            Console.WriteLine("Enter the new price: ");
            string inputPrice = Console.ReadLine();

            double newPrice = System.Convert.ToDouble(inputPrice);
            if (newPrice <= 0)
            {
                Console.WriteLine("Invalid price input. Please enter a valid positive price.");
                return;
            }
            roomToUpdate.Update(roomType, newPrice);
            StoreRooms();

            Console.WriteLine($"Room {roomToUpdate.getNumber()} updated successfully.");
        }
        public void ReserveRoom(Guest guest)
        {
            var availableRooms = Rooms.Where(r => r.isAvailabile()).ToList();

            if (availableRooms.Count == 0)
            {
                Console.WriteLine("No available rooms at the moment.");
                return;
            }


            Console.WriteLine("Available Rooms:");
            foreach (var room in availableRooms)
            {
                Console.WriteLine($"Room Number: {room.getNumber()}, Type: {room.getType()}, Price: {room.getPrice()}");
            }

            Room selectedRoom = null;
            string roomNumber = "";
            while (true)
            {
                Console.WriteLine("Enter Room Number: ");
                roomNumber = Console.ReadLine();

                selectedRoom = availableRooms.Find(r => r.getNumber() == roomNumber);
                if (selectedRoom == null)
                {
                    Console.WriteLine("Invalid Room Number.Try Again.");
                }
                else
                {
                    break;
                }
            }


            int numberOfDays = 0;
            DateTime checkIn = DateTime.Now;
            DateTime checkOut = DateTime.Now;
            while (true)
            {
                Console.Write("Enter Check-In Date (yyyy-mm-dd): ");
                string checkInDate = Console.ReadLine();

                Console.Write("Enter Check-Out Date (yyyy-mm-dd): ");
                string checkOutDate = Console.ReadLine();


                checkIn = DateTime.Parse(checkInDate);
                checkOut = DateTime.Parse(checkOutDate);
                numberOfDays = (checkOut - checkIn).Days;
                if (numberOfDays <= 0)
                {
                    Console.WriteLine("Check-out date must be after the check-in date.");
                }
                else
                {
                    break;
                }
            }

            Console.WriteLine("For Breakfast enter B");
            Console.WriteLine("For Breakfast and Lunch enter BL");
            Console.WriteLine("For Full Board enter FB");
            double mealMultiplier = 0;
            string mealChoice = "";
            while (true)
            {
                Console.WriteLine("Select Meal Plan:");
                mealChoice = Console.ReadLine();

                switch (mealChoice)
                {
                    case "B":
                        mealMultiplier = 1;
                        break;
                    case "BL":
                        mealMultiplier = 1.2;
                        break;
                    case "FB":
                        mealMultiplier = 1.4;
                        break;
                    default:
                        Console.WriteLine("Innalid choice. Choose again.");
                        continue;
                }
                break;
            }


            double amount = numberOfDays * selectedRoom.getPrice() * mealMultiplier;

            if (checkIn == new DateTime(2025, 2, 1) || checkIn == new DateTime(2025, 4, 22) || checkIn == new DateTime(2025, 10, 10))
            {
                amount *= 0.6;
            }


            string reservationID = "";
            while (true)
            {
                Console.WriteLine("Enter Reservation ID (4-digit number): ");
                reservationID = Console.ReadLine();

                if (reservationID.Length == 4)
                {
                    var exists = Reservations.Find(r => r.getID() == reservationID);
                    if (exists != null)
                    {
                        Console.WriteLine("Reservation ID already exists. Please enter a unique ID.");
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Please enter a 4-digit number");
                }
            }


            Reservation newReservation = new Reservation(
            reservationID,
            roomNumber,
            guest.getID(),
            checkIn,
            checkOut,
            "confirmed",
            mealChoice
            );

            Reservations.Add(newReservation);
            StoreReservations();

            string billNumber = "";
            while (true)
            {
                Console.Write("Enter Bill Number: ");
                billNumber = Console.ReadLine();
                var billexists = Payments.Find(p => p.getBillNumber() == billNumber);
                if (billexists != null)
                {
                    Console.WriteLine("Bill number already exists. Please enter a unique bill number.");
                }
                else
                {
                    break;
                }
            }

            Payment payment = new Payment(billNumber, guest.getID(), "reservation", "not paid", amount);
            Payments.Add(payment);
            StorePayments();

            selectedRoom.setAvailability(false);
            StoreRooms();

            Console.WriteLine($"Reservation successful! Reservation ID: {reservationID}");
            Console.WriteLine($"Total amount: {amount} (Payable upon check-in).");
        }
        public void RequestService(Guest guest)
        {
            Console.WriteLine("Available Services:");
            Console.WriteLine("1. Car Rental");
            Console.WriteLine("2. Kids Zone");

            bool flag = true;
            string serviceDescription = "";
            int ch = 0;
            while (flag)
            {
                Console.Write("Enter your choice: ");
                string c = Console.ReadLine();
                ch = Convert.ToInt32(c);

                switch (ch)
                {
                    case 1:
                        serviceDescription = "car rental";
                        flag = false;
                        break;
                    case 2:
                        serviceDescription = "kids zone";
                        flag = false;
                        break;
                    default:
                        Console.WriteLine("Invalid service choice.");
                        break;
                }
            }

            Console.Write("Enter the number of rental days (for car rental) or number of children (for kids zone): ");//checking
            string n = Console.ReadLine();
            int quantity = Convert.ToInt32(n);
            if (quantity < 0)
            {
                Console.WriteLine("Invailid quantity.");
            }
            double cost = 0;
            if (ch == 1)
                cost = quantity * 10;
            else if (ch == 2) cost = quantity * 5;

            string serviceID = "";
            while (true)
            {
                Console.Write("Enter service ID: ");
                serviceID = Console.ReadLine();

                if (Services.Any(s => s.getID() == serviceID))
                {
                    Console.WriteLine("Service ID already exists. Please enter a unique ID.");
                }
                else
                {
                    break;
                }
            }

            Service newService = new Service(serviceID, guest.getID(), serviceDescription, n);
            Services.Add(newService);
            StoreServives();

            string billNumber = "";
            while (true)
            {
                Console.Write("Enter Bill Number: ");
                billNumber = Console.ReadLine();

                if (Payments.Any(p => p.getBillNumber() == billNumber))
                {
                    Console.WriteLine("Bill number already exists. Please enter a unique bill number.");
                }
                else
                {
                    break;
                }
            }

            Payment payment = new Payment(billNumber, guest.getID(), serviceDescription, "not paid", cost);
            Payments.Add(payment);
            StorePayments();
            Console.WriteLine($"Service requested. Service ID: {serviceID}");
            Console.WriteLine($"Total amount: {cost} (Payable upon check-in).");
        }
        public void payForReservation(Guest guest)
        {
            Console.WriteLine("Unpaid Reservation Bills:");
            var unpaidReservationPayments = Payments
                .Where(p => p.getguestID() == guest.getID() && p.getStatus() == "not paid" && p.getSource() == "reservation")
                .ToList();

            if (unpaidReservationPayments.Count == 0)
            {
                Console.WriteLine("You have no unpaid reservation bills.");
                return;
            }

            foreach (var payment in unpaidReservationPayments)
            {
                Console.WriteLine($"Bill Number: {payment.getBillNumber()}, Reservation: {payment.getSource()}, Amount: {payment.getAmount()}");
            }


            string billNumber = "";
            Payment paymentToUpdate = null;
            while (true)
            {
                Console.Write("Enter the bill number to pay: ");
                billNumber = Console.ReadLine();

                paymentToUpdate = unpaidReservationPayments.Find(p => p.getBillNumber() == billNumber);
                if (paymentToUpdate == null)
                {
                    Console.WriteLine("Invalid bill number.");
                    return;
                }
                else
                {
                    break;
                }
            }

            if (guest.GetBankBalance() < paymentToUpdate.getAmount())
            {
                Console.WriteLine("Insufficient funds.");
                return;
            }

            guest.UpdateBankBalance(guest.GetBankBalance() - paymentToUpdate.getAmount());
            paymentToUpdate.setStatus("paid");

            StoreGuests();
            StorePayments();
            Console.WriteLine($"Payment successful! Bill Number: {billNumber}");
        }
        public void payForService(Guest guest)
        {
            Console.WriteLine("Unpaid Service Bills:");
            var unpaidServicePayments = Payments
                .Where(p => p.getguestID() == guest.getID()
                            && p.getStatus() == "not paid"
                            && (p.getSource() == "car rental" || p.getSource() == "kids zone"))
                .ToList();

            if (unpaidServicePayments.Count == 0)
            {
                Console.WriteLine("You have no unpaid service bills.");
                return;
            }

            foreach (var payment in unpaidServicePayments)
            {
                Console.WriteLine($"Bill Number: {payment.getBillNumber()}, Service: {payment.getSource()}, Amount: {payment.getAmount()}");
            }

            string billNumber = "";
            Payment paymentToUpdate = null;
            while (true)
            {
                Console.Write("Enter the bill number to pay: ");
                billNumber = Console.ReadLine();

                paymentToUpdate = unpaidServicePayments.FirstOrDefault(p => p.getBillNumber() == billNumber);
                if (paymentToUpdate == null)
                {
                    Console.WriteLine("Invalid bill number.");
                }
                else
                {
                    break;
                }
            }
            if (guest.GetBankBalance() < paymentToUpdate.getAmount())
            {
                Console.WriteLine("Insufficient funds.");
                return;
            }

            guest.UpdateBankBalance(guest.GetBankBalance() - paymentToUpdate.getAmount());
            paymentToUpdate.setStatus("paid");

            StoreGuests();
            StorePayments();
            Console.WriteLine($"Payment successful! Bill Number: {billNumber}");
        }
        public void GenerateProfitReport()
        {
            double roomReservationProfit = 0;
            double carRentalProfit = 0;
            double kidsZoneProfit = 0;

            foreach (var payment in Payments)
            {
                if (payment.getStatus() == "paid")
                {
                    switch (payment.getSource())
                    {
                        case "reservation":
                            roomReservationProfit += payment.getAmount();
                            break;

                        case "car rental":
                            carRentalProfit += payment.getAmount();
                            break;

                        case "kids zone":
                            kidsZoneProfit += payment.getAmount();
                            break;
                    }
                }
            }
            Console.WriteLine($"Room Reservation Profit: {roomReservationProfit}");
            Console.WriteLine($"Car Rental Profit: {carRentalProfit}");
            Console.WriteLine($"Kids Zone Profit: {kidsZoneProfit}");
        }
        public void AddRoom()
        {
            string newRoomNumber = "";
            while (true)
            {
                Console.WriteLine("Enter a unique room number: ");
                newRoomNumber = Console.ReadLine();

                var existingRoom = Rooms.Find(r => r.getNumber() == newRoomNumber);
                if (existingRoom != null)
                {
                    Console.WriteLine("Room number already exists. Please enter a unique room number.");
                }
                else
                {
                    break;
                }
            }

            string roomType = "";
            while (true)
            {
                Console.WriteLine("Enter the room type (single, double, suite): ");
                roomType = Console.ReadLine().ToLower();

                if (roomType == "single" || roomType == "double" || roomType == "suite")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid room type. Please enter 'single', 'double', or 'suite'.");
                }
            }

            Console.WriteLine("Enter the room price: ");
            double Price = Convert.ToDouble(Console.ReadLine());

            Room newRoom = new Room(newRoomNumber, roomType, Price, true);
            Rooms.Add(newRoom);
            StoreRooms();

            Console.WriteLine($"Room {newRoomNumber} added successfully.");
        }
        public void AddGuest()
        {
            Console.WriteLine("Enter Name:");
            string guestname = Console.ReadLine();
            Console.WriteLine("Enter passwword:");
            string pass = Console.ReadLine();
            Console.WriteLine("Enter phoneNO:");
            string phone = Console.ReadLine();
            Console.WriteLine("Enter balance:");
            double b = Convert.ToDouble(Console.ReadLine());

            string guestID = "";
            while (true)
            {
                Console.WriteLine("Enter NationalID:");
                guestID = Console.ReadLine();
                var existingGuest = Guests.Find(g => g.getID() == guestID);
                if (existingGuest != null)
                {
                    Console.WriteLine("A guest with this National ID already exists. Please enter a unique ID.");
                }
                else
                {
                    break;
                }
            }
            Guest newGuest = new Guest(guestID, guestname, pass, phone, b);
            Guests.Add(newGuest);
            StoreGuests();
            Console.WriteLine("New guest added successfully.");
        }


        public void LoadGuests()
        {
            try
            {
                FileStream fs = new FileStream("guests.txt", FileMode.Open, FileAccess.Read);
                BinaryFormatter bf = new BinaryFormatter();
                Guests = (List<Guest>)bf.Deserialize(fs);
                fs.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
            }
        }
        public void LoadReservations()
        {
            try
            {
                FileStream fs = new FileStream("reservations.txt", FileMode.Open, FileAccess.Read);
                BinaryFormatter bf = new BinaryFormatter();
                Reservations = (List<Reservation>)bf.Deserialize(fs);
                fs.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
            }
        }
        public void LoadServices()
        {
            try
            {
                FileStream fs = new FileStream("services.txt", FileMode.Open, FileAccess.Read);
                BinaryFormatter bf = new BinaryFormatter();
                Services = (List<Service>)bf.Deserialize(fs);
                fs.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
            }
        }
        public void LoadPayments()
        {
            try
            {
                FileStream fs = new FileStream("payments.txt", FileMode.Open, FileAccess.Read);
                BinaryFormatter bf = new BinaryFormatter();
                Payments = (List<Payment>)bf.Deserialize(fs);
                fs.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
            }
        }
        public void LoadRooms()
        {
            try
            {
                FileStream fs = new FileStream("rooms.txt", FileMode.Open, FileAccess.Read);
                BinaryFormatter bf = new BinaryFormatter();
                Rooms = (List<Room>)bf.Deserialize(fs);
                fs.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
            }
        }

        public void StoreGuests()
        {
            FileStream fs = new FileStream("guests.txt", FileMode.Create, FileAccess.Write);
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, Guests);
            fs.Close();
        }
        public void StoreReservations()
        {
            FileStream fs = new FileStream("reservations.txt", FileMode.Create, FileAccess.Write);
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, Reservations);
            fs.Close();
        }
        public void StoreServives()
        {
            FileStream fs = new FileStream("services.txt", FileMode.Create, FileAccess.Write);
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, Services);
            fs.Close();
        }
        public void StorePayments()
        {
            FileStream fs = new FileStream("payments.txt", FileMode.Create, FileAccess.Write);
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, Payments);
            fs.Close();
        }
        public void StoreRooms()
        {
            FileStream fs = new FileStream("rooms.txt", FileMode.Create, FileAccess.Write);
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, Rooms);
            fs.Close();
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            HotelSystem HS = new HotelSystem();
            bool run = true;
            while (run)
            {
                Console.Clear();
                Console.WriteLine("1. Login as Manager");
                Console.WriteLine("2. Login as Guest");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":

                        Manager manager = HS.managerLogin();
                        if (manager != null)
                        {
                            bool flag = true;
                            while (flag)
                            {
                                Console.Clear();
                                Console.WriteLine("Welcome manager");
                                Console.WriteLine("1. View all Guests");
                                Console.WriteLine("2. View all Reservations");
                                Console.WriteLine("3. View all Services");
                                Console.WriteLine("4. View all Payments");
                                Console.WriteLine("5. View all Rooms");
                                Console.WriteLine("6. Update Room Information");
                                Console.WriteLine("7. Generate Profit Report");
                                Console.WriteLine("8. Logout");

                                Console.Write("Choose an option: ");
                                string managerChoice = Console.ReadLine();

                                switch (managerChoice)
                                {
                                    case "1":
                                        HS.ViewAll("Guests");
                                        Console.ReadKey();
                                        break;
                                    case "2":
                                        HS.ViewAll("Reservations");
                                        Console.ReadKey();
                                        break;
                                    case "3":
                                        HS.ViewAll("Services");
                                        Console.ReadKey();
                                        break;
                                    case "4":
                                        HS.ViewAll("Payments");
                                        Console.ReadKey();
                                        break;
                                    case "5":
                                        HS.ViewAll("Rooms");
                                        Console.ReadKey();
                                        break;
                                    case "6":
                                        HS.UpdateRoom();
                                        Console.ReadKey();
                                        break;
                                    case "7":
                                        HS.GenerateProfitReport();
                                        Console.ReadKey();
                                        break;
                                    case "8":
                                        Console.WriteLine("Logging out...");
                                        flag = false;
                                        break;
                                    default:
                                        Console.WriteLine("Invalid choice. Try again.");
                                        break;
                                }
                            }
                        }
                        break;

                    case "2":
                        Console.Clear();
                        Guest guest = null;
                        while (true)
                        {
                            Console.Write("Enter your National ID: ");
                            string guestID = Console.ReadLine();
                            Console.Write("Enter your Password: ");
                            string guestPassword = Console.ReadLine();
                            guest = HS.Guestlogin(guestID, guestPassword);
                            if (guest != null)
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Your Login Information is incorrect...Please Try Again");
                            }
                        }
                        bool flag2 = true;
                        while (flag2)
                        {
                            Console.Clear();
                            Console.WriteLine($"Welcome {guest.GetName()}");
                            Console.WriteLine("1. Reserve a Room");
                            Console.WriteLine("2. Request a Service");
                            Console.WriteLine("3. Check-in");
                            Console.WriteLine("4. Check-out");
                            Console.WriteLine("5. Pay for a Reservation");
                            Console.WriteLine("6. Pay for a Service");
                            Console.WriteLine("7. Logout");

                            Console.Write("Choose an option: ");
                            string guestChoice = Console.ReadLine();

                            switch (guestChoice)
                            {
                                case "1":
                                    HS.ReserveRoom(guest);
                                    Console.ReadKey();
                                    break;
                                case "2":
                                    HS.RequestService(guest);
                                    Console.ReadKey();
                                    break;
                                case "3":
                                    HS.CheckIn(guest);
                                    Console.ReadKey();
                                    break;
                                case "4":
                                    HS.CheckOut(guest);
                                    Console.ReadKey();
                                    break;
                                case "5":
                                    HS.payForReservation(guest);
                                    Console.ReadKey();
                                    break;
                                case "6":
                                    HS.payForService(guest);
                                    Console.ReadKey();
                                    break;
                                case "7":
                                    Console.WriteLine("Logging out...");
                                    flag2 = false;
                                    break;
                                default:
                                    Console.WriteLine("Invalid choice. Try again.");
                                    break;
                            }
                        }
                        break;

                    case "3":
                        Console.WriteLine("Good bye");
                        run = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        Console.ReadKey();
                        break;
                }


            }


        }

    }
}




