using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SAAB_Developer_Test
{
    //core class responsible for handling booking data
    public class BookingLogic
    {
        //create base rent value properties
        public double BaseDayRental { get; set; }
        public double KmPrice { get; set; }

        //class constructor
        public BookingLogic()
        {
            //initialise base rental values
            BaseDayRental = 10;
            KmPrice = 0.5;
        }

        //method to create a booking record
        public int RegisterBooking(string bookingNr, DateTime customerDoB, string carType, DateTime bookingTime, int carMileage)
        {
            try //try to save new booking
            {
                Booking newBooking = new Booking();//create new booking object
                                                   //assign some values to it (needed to make a booking)
                newBooking.BookingNr = bookingNr;
                newBooking.CustomersDoB = customerDoB;
                newBooking.CarCategory = carType;
                newBooking.BookingTime = bookingTime;
                newBooking.Mileage = carMileage;
                //save the booking to the database
                BookingHelper.SaveBooking(newBooking);
                return 0;

            }
            catch (Exception e)//catch any errors and show error message
            {
                MessageBox.Show("Could not save booking: " + e.ToString());
                return 1;
            }
        }

        //method handling booking returns
        public double ReturnCar(Booking booking, DateTime returnTime, int carMileage)
        {            
            int numberOfDays = (returnTime - booking.BookingTime).Days; //calculate days
            if (numberOfDays <= 0) numberOfDays = 1;//make sure days never go to negative
            int numberOfKm = carMileage - booking.Mileage; //calculate distance
            if (numberOfKm < 0) numberOfKm = 0;//make sure distance is never negative
            double price = CalculatePrice(booking.CarCategory, numberOfDays, numberOfKm);//calculate price   
            return price;//return price
        }//end of Return Car


        //method for calculating price
        public double CalculatePrice(string type, int numberOfDays, double numberOfKm)
        {
            double price = 0; //create temporary variable for price and initialise it

            if(numberOfDays == 0) { numberOfDays = 1; }//make sure that booking always lasts at least a day

            //based on car type calculate price
            switch (type)
            {
                case "MiniBus":
                    price = BaseDayRental * numberOfDays * 1.7 + KmPrice * numberOfKm * 1.5;
                    break;

                case "SmallCar":
                    price = numberOfDays * BaseDayRental;
                    break;

                case "Van":
                    price =BaseDayRental * numberOfDays * 1.2 + KmPrice * numberOfKm;
                    break;
            }//end of switch

            return price;

        }//end of CalculatePrice

    }//end of BookingLogic class

    public enum VehicleTypes
    {
        SmallCar, Van, MiniBus
    }

    //Booking class to store all of the necesary data
    [Table(Name="BookingsTable")]
    public class Booking
    {
        public Booking()
        {
            //Initialise components if needed
        }
        [Column(IsPrimaryKey = true)]
        public string BookingNr { get; set; }

        [Column]
        public DateTime CustomersDoB { get; set; }

        [Column]
        public string CarCategory { get; set; }

        [Column]
        public DateTime BookingTime { get; set; }        

        [Column]
        public int Mileage { get; set; }        

    }//end of Booking class


    //responsible for handling connection to the database
    public class BookingsDataBase : DataContext
    {
        public Table<Booking> bookingTable; //table to use
        public BookingsDataBase(string connection) : base(connection) { } //constructor to make connection

    }//end of BookingsDataBase


    public static class BookingHelper
    {
        //connection string to the database
        static string connectionString = "Data Source = localhost; Initial Catalog = master; Integrated Security = True";

        //method to get all records from the table
        public static List<Booking> GetAllBookings()
        {
            BookingsDataBase dataBase = new BookingsDataBase(connectionString);//connect to database

            //select all records
            var bookings = from row in dataBase.bookingTable select row;
            //return a list of all returned records
            return bookings.ToList();

        }//end of GetAllBookings


        //method to get a specific record
        public static Booking GetBooking(string bookingNumber)
        {
            BookingsDataBase dataBase = new BookingsDataBase(connectionString);//connect to database

            //select all records
            var bookings = from row in dataBase.bookingTable where row.BookingNr == bookingNumber select row;

            List<Booking> b = bookings.ToList();//get all results to a list

            if (b[0] != null)
            {
                return b[0];//return first match
            }
            else
            {
                return new Booking(); // return empty object if no entries were found
            }

        }//end of getBooking


        //method to save new record
        public static void SaveBooking(Booking booking)
        {
            BookingsDataBase dataBase = new BookingsDataBase(connectionString);//connect to database

            dataBase.bookingTable.InsertOnSubmit(booking);//insert new record to the table

            try
            {
                dataBase.SubmitChanges();//submit all changes to the database
            }
            catch (Exception e)//catch any errors
            {
                MessageBox.Show(e.ToString());//show error message
            }

        }//end of saveBooking

    }//end of BookingHelper class


}
