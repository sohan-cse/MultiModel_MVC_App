using System;
using System.Collections.Generic;

namespace MultiModel_MVC_App.Models;

public partial class Fee
{
    public int ReceiptId { get; set; }

    public int? StudentId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal? Amount { get; set; }

    public virtual Student? Student { get; set; }
}
