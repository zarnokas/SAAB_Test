using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Linq.Mapping;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace SAAB_Developer_Test
{
    public partial class Form1 : Form
    {
        //create blank newBooking object to be used later by other methods
        BookingLogic newBooking = new BookingLogic();        

        public Form1()
        {
            InitializeComponent();

            //populate list in our form
            foreach (string type in Enum.GetNames(typeof(VehicleTypes)))
            {
                listCars.Items.Add(type);
            }

            populateBookingList();


        }//end of From1

        private void btnBook_Click(object sender, EventArgs e)
        {
            //create a new Booking and save it to the database
            newBooking.RegisterBooking(
                txtBookingNr.Text,  //get booking number from txt field
                dateCusDoB.Value,  //get DoB from date field
                listCars.SelectedItem.ToString(), //get car type from car list
                dateBooking.Value, //get booking date from date field
                Int32.Parse(numMileage.Value.ToString())); //get mileage and parse it to int

            //update bookings list to show latest booking
            populateBookingList();

        }//end of btnBook

        private void btnReturn_Click(object sender, EventArgs e)
        {
            //create booking object and fill it with data from DB
            Booking booking = BookingHelper.GetBooking(txtBookingNr.Text);
            //calculate price
            double price = newBooking.ReturnCar(booking, dateBooking.Value, Int32.Parse(numMileage.Value.ToString()));
            //show price
            MessageBox.Show("Price to pay: " + price);

        }//end of btnReturn
        
        private void populateBookingList()
        {
            //clear the list from any existing items
            listBookings.Items.Clear();
            //create booking list
            List<Booking> bl = new List<Booking>();
            //populate list
            bl = BookingHelper.GetAllBookings();
            //populate list on the form (display it)
            foreach (Booking b in bl)
            {
                listBookings.Items.Add(b.BookingNr + " || " + b.CarCategory + " || " + b.Mileage + "km || " + b.BookingTime);
            }

        }//end of populate booking list
        

    }

    
    
    
    //enum for possible vehicle types
    
}
