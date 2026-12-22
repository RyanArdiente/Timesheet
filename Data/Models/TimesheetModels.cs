using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Timesheet.Data.Models;

public class Hours
{
    public int HoursId { get; set; }
    public DateTime Date { get; set; }
    public int HoursWorked { get; set; }
    public Decimal TimesheetFormattedHours { get; set; }
    public int SchoolId { get; set; }
    public int PositionId { get; set;  }
    public int SubstituteCodeId { get; set;  }
    public School? School { get; set; }
    public Position? Position { get; set;  }
    public SubstituteCode? SubstituteCode { get; set; }

}
public class School
{
    public int SchoolId { get; set; }
    public required string SchoolType { get; set; }
    public required string Name { get; set;  }
    public bool IsActive { get; set; } = true;


}
public class SubstituteCode
{
    public int SubstituteCodeId { get; set; }

    public required string Name { get; set; }
    public int SchoolId { get; set; }
    public bool IsActive { get; set; } = true;
    public School? School { get; set; }
}
public class Position
{
    public int PositionId { get; set; }
    public required string Name { get; set; }
    public int PositionRateId { get; set;  }

    public bool IsActive { get; set; } = true;
    public PositionRate? PositionRate { get; set; }
}
public class PositionRate
{
    public int PositionRateId { get; set; }
    public double HourlyRate {  get; set; }
    public bool IsActive { get; set; } = true;

}