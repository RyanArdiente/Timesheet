using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Timesheet.Data.Models;

public class Hours
{
    public int HoursId { get; set; }
    public DateTime Date { get; set; }
    public int SchoolId { get; set; }
    public int HoursWorked { get; set; }
    public Decimal TimesheetFormattedHours { get; set; }
    public required Position Position { get; set;  }
        
}
public class School
{
    public int SchoolId { get; set; }
    public required SchoolType SchoolType { get; set; }
    public required string Name { get; set;  }
    public bool isActive { get; set; } = true;


}
public class SchoolType
{
    public int SchoolTypeID { get; set;  }
    public required string Name { get; set; }
    public bool IsActive { get; set; }
}
public class SubstituteCode
{
    public int SubstituteId { get; set; }
    public required string Name { get; set; }
    public bool isActive { get; set; } = true;

}
public class Position
{
    public int PositionId { get; set; }
    public required string Name { get; set; }
    public required PositionType PostionType { get; set; }
    public required PositionRate PositionRate { get; set; }
    public bool isActive { get; set; } = true;
}
public class PositionRate
{
    public int PostionRateId { get; set; }
    public decimal HourlyRate {  get; set; }
    public bool isActive { get; set; } = true;

}
public class PositionType
{
    public int PostionTypeId { get; set; }
    public required string Name { get; set; }
    public bool IsActive { get; set; } = true;
}
