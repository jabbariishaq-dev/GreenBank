using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenBank.Models;

[Table("Customer_TBL")]
public class Customer
{
    [Key]
    public int CustomerId { get; set; }
    public string fName { get; set; }
    public string lName { get; set; }
    public string NationalId { get; set; }
    public string FatherName { get; set; }
    public string PostAddress { get; set; }
    public string PostalCode { get; set; }
    public string SIMNumber { get; set; }
    public string Birth { get; set; }
    public DateTime CatratedAt { get; set; }
    public string Password { get; set; }

public Customer()
{
    
}
    public Customer(string fname, string lname, string natinalid, string fathername, string postalcode, string postaddress, string simno, string brith, string pass)
    {
        fName =fname;
        lName=lname;
        NationalId=natinalid;
        FatherName=fathername;
        PostalCode=postalcode;
        PostAddress=postaddress;
        SIMNumber =simno;
        Birth=brith;
        Password=pass;
    }
}
