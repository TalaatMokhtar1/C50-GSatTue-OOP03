using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7
{
    internal class Driver
    {
        private int driverId = 1;
        private string fullName = "Unknown Driver";
        private string phoneNumber = "0000000000";

        public int DriverId
        {
            get { return driverId; }
            set
            {
                if (value > 0)
                {
                    driverId = value;
                }
            }
        }

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    fullName = value;
                }
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    phoneNumber = value;
                }
            }
        }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}