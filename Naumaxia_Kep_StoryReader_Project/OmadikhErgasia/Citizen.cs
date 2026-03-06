using System;

namespace OmadikhErgasia
{
    internal class Citizen
    {
        String fullName;
        String email;
        String phoneNumber;
        DateTime birthDate;
        String applicationType;
        String homeAddress;
        DateTime sentTime;

        public Citizen(String fullName, String email, String phoneNumber, DateTime birthDate, String applicationType, String homeAddress, DateTime sentTime) 
        {
            this.fullName = fullName;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.birthDate = birthDate;
            this.applicationType = applicationType;
            this.homeAddress = homeAddress;
            this.sentTime = sentTime;
        }

        public override String ToString()
        {
            return "Ονοματεπώνυμο: " + fullName + "\nEmail: " + email + "\nΤηλέφωνο: " 
                + phoneNumber + "\nΗμερομηνία Γέννησης: " + birthDate.ToString("yyyy-MM-dd") + "\nΕίδος αιτήματος: " 
                + applicationType + "\nΔιεύθυνση κατοικίας: " + homeAddress + "\nΗμερομηνία - ώρα αιτήματος: " + sentTime;
        }
    }
}