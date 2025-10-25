using System;
using System.Net;
using System.Data;
using System.Data.SqlClient;

    public class Program
    {

    static string connectionString = "Server=. ; Database = ContactsDB; User Id=sa ; Password=sa123456";
    static void PrintAllContects()
    {
        SqlConnection connection = new SqlConnection(connectionString);

        string query = "Select * from Contacts";

        SqlCommand Command =  new SqlCommand(query, connection);


        try
        {
            connection.Open();

            SqlDataReader reader = Command.ExecuteReader();

            while (reader.Read())
            {
                int contactID = (int)reader["ContactID"];
                string firstName = (string)reader["FirstName"];
                string LastName = (string)reader["LastName"];
                string email = (string)reader["Email"];
                string phone = (string)reader["Phone"];
                string address = (string)reader["Address"];
                int countryID = (int)reader["countryID"];

                Console.WriteLine($"Contact ID : {contactID}");
                Console.WriteLine($"Name : {firstName} {LastName}");
                Console.WriteLine($"Email : {email}");
                Console.WriteLine($"Phone : {phone}");
                Console.WriteLine($"Address : {address}");
                Console.WriteLine($"country ID: {countryID}");
                Console.WriteLine();
            }

            reader.Close();
            connection.Close();
        }

        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void PrintAllContectswhithFirstName( string FirstName)
    {
        SqlConnection connection = new SqlConnection(connectionString);

        string query = "Select * from Contacts where FirstName = @FirstName";

        SqlCommand Command = new SqlCommand(query, connection);

        Command.Parameters.AddWithValue("@FirstName", FirstName);


        try
        {
            connection.Open();

            SqlDataReader reader = Command.ExecuteReader();

            while (reader.Read())
            {
                int contactID = (int)reader["ContactID"];
                string firstName = (string)reader["FirstName"];
                string LastName = (string)reader["LastName"];
                string email = (string)reader["Email"];
                string phone = (string)reader["Phone"];
                string address = (string)reader["Address"];
                int countryID = (int)reader["countryID"];

                Console.WriteLine($"Contact ID : {contactID}");
                Console.WriteLine($"Name : {firstName} {LastName}");
                Console.WriteLine($"Email : {email}");
                Console.WriteLine($"Phone : {phone}");
                Console.WriteLine($"Address : {address}");
                Console.WriteLine($"country ID: {countryID}");
                Console.WriteLine();
            }

            reader.Close();
            connection.Close();
        }

        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void SearchContactStartWith(string StartWhith)
    {
        SqlConnection connection = new SqlConnection(connectionString);

        string query = "Select * from Contacts where FirstName like '' + @StartWhith + '%'  ";

        SqlCommand Command = new SqlCommand(query, connection);

        Command.Parameters.AddWithValue("@StartWhith", StartWhith);


        try
        {
            connection.Open();

            SqlDataReader reader = Command.ExecuteReader();

            while (reader.Read())
            {
                int contactID = (int)reader["ContactID"];
                string firstName = (string)reader["FirstName"];
                string LastName = (string)reader["LastName"];
                string email = (string)reader["Email"];
                string phone = (string)reader["Phone"];
                string address = (string)reader["Address"];
                int countryID = (int)reader["countryID"];

                Console.WriteLine($"Contact ID : {contactID}");
                Console.WriteLine($"Name : {firstName} {LastName}");
                Console.WriteLine($"Email : {email}");
                Console.WriteLine($"Phone : {phone}");
                Console.WriteLine($"Address : {address}");
                Console.WriteLine($"country ID: {countryID}");
                Console.WriteLine();
            }

            reader.Close();
            connection.Close();
        }

        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static string GetFirstName(int ContactID)
    {
        string FirstName = "";

        SqlConnection connection = new SqlConnection(connectionString);

        string query = "Select FirstName from Contacts where ContactID = @ContactID ";

        SqlCommand Command = new SqlCommand(query, connection);

        Command.Parameters.AddWithValue("@ContactID", ContactID);


        try
        {
            connection.Open();

            object result  = Command.ExecuteScalar();

            if ( result != null )
            {
                FirstName = result.ToString();
            }
            
            connection.Close();
        }

        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

         return FirstName;

    }


    static bool FindContactByID(int ContactID, ref stContact ContactInfo)
    {
        bool IsFound = false;

        SqlConnection connection = new SqlConnection(connectionString);
        string query = "Select * From Contacts Where ContactID = @ContactID";
        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@ContactID", ContactID);

        try
        {
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                IsFound = true;
                ContactInfo.ID = (int)reader["ContactID"];
                ContactInfo.FirstName = (string)reader["FirstName"];
                ContactInfo.LastName = (string)reader["LastName"];
                ContactInfo.Email = (string)reader["Email"];
                ContactInfo.Phone = (string)reader["Phone"];
                ContactInfo.Address = (string)reader["Address"];
                ContactInfo.CountryID = (int)reader["CountryID"];

            }
            else
            {
                IsFound = false;

            }
            reader.Close();
            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);

        }
        return IsFound;
    }
    public struct stContact
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public int CountryID { get; set; }
      




    }

    static void PrintFoundContactByID()
    {

        stContact Contact = new stContact();

        if (FindContactByID(1, ref Contact))
        {
            Console.WriteLine($"\nContact ID   : {Contact.ID}");
            Console.WriteLine($"Name         : {Contact.FirstName} {Contact.LastName}");
            Console.WriteLine($"Email        : {Contact.Email}");
            Console.WriteLine($"Phone        : {Contact.Phone}");
            Console.WriteLine($"Address      : {Contact.Address}");
            Console.WriteLine($"Country ID   : {Contact.CountryID}");
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("\nContact ID Is not found!");
        }

    }


    static void AddNewContact(stContact contact)
    {
        SqlConnection connection = new SqlConnection(connectionString);

        string query = @"INSERT INTO Contacts
           (FirstName
           ,LastName
           ,Email
           ,Phone
           ,Address
           ,CountryID)
     VALUES
            
           (@FirstName
           ,@LastName
           ,@Email
           ,@Phone
           ,@Address
           ,@CountryID);

           select SCOPE_IDENTITY()";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@FirstName", contact.FirstName);
        command.Parameters.AddWithValue("@LastName", contact.LastName);
        command.Parameters.AddWithValue("@Email", contact.Email);
        command.Parameters.AddWithValue("@Phone", contact.Phone);
        command.Parameters.AddWithValue("@Address", contact.Address);
        command.Parameters.AddWithValue("@CountryID", contact.CountryID);

        try
        {
            connection.Open();

            object result =  command.ExecuteScalar();

            if (result != null && int.TryParse(result.ToString(), out int insertedID))
            {
                Console.WriteLine($"New inserted ID : {insertedID}");
            }
            else
            {
                Console.WriteLine("Failed");
            }
           
        }
        catch (Exception ex) 
        {
            Console.WriteLine("Error: " + ex.Message);
        }

        connection.Close();

    }
       

    static void  UpdateConatact( int IDNumber , stContact Contact )
    {
       SqlConnection connection = new SqlConnection (connectionString);

        string query = @"UPDATE [dbo].[Contacts]
          SET FirstName = @FirstName           
             WHERE ContactID = 1";

       SqlCommand command = new SqlCommand (query, connection);

        command.Parameters.AddWithValue("@FirstName", Contact.FirstName);


        try
        {
            connection.Open();

            int EffectedRows = command.ExecuteNonQuery();

            if (EffectedRows > 0)
            {
                Console.WriteLine("ContactInfo Was updated successfully");
            }
            else
            {
                Console.WriteLine("Couldn't update ContactInfo");
            }

            connection.Close();

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

    }

    static void Main(string[] args)
    {


        //   PrintFoundContactByID();

        stContact contact = new stContact
        {
            FirstName = "cirs",
             LastName = "ronaldo",
             Email = "rooo@gmail.com",
             Phone = "92433345",
             Address = "1e3 nn Strret",
             CountryID = 3    
        };

        AddNewContact(contact);


        // PrintAllContects();
        //
        //
        UpdateConatact(1 , contact);



    }
}











