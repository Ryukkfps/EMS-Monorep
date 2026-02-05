using DocumentFormat.OpenXml.Bibliography;
using EMS.Data;
using EMS.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Logging;
using Microsoft.EntityFrameworkCore;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using EMS.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace EMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendancesController : ControllerBase
    {
        private readonly EMSDbContext _context;

        public AttendancesController(EMSDbContext context)
        {
            _context = context;
        }

        // GET: api/Attendances
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Attendance>>> GetAttendances()
        {
            return await _context.Attendances.ToListAsync();
        }

        // GET: api/Attendances/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Attendance>> GetAttendance(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);

            if (attendance == null)
            {
                return NotFound();
            }

            return attendance;
        }

        // PUT: api/Attendances/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAttendance(int id, Attendance attendance)
        {
            if (id != attendance.AttendaceID)
            {
                return BadRequest();
            }

            _context.Entry(attendance).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AttendanceExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Attendances
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPost]
        //public async Task<ActionResult<Attendance>> PostAttendance(List<Attendance> attendances)
        //{
        //    try
        //    {
        //        foreach (var attendance in attendances)
        //        {
        //            if (attendance == null)
        //            {
        //                return BadRequest("One or more attendance records are null.");
        //            }

        //            if (attendance.CheckInTime.HasValue && attendance.CheckOutTime.HasValue)
        //            {
        //                var baseDate = attendance.Date.Value.Date;

        //                var checkIn = baseDate
        //                    .Add(attendance.CheckInTime.Value.ToTimeSpan());

        //                var checkOut = baseDate
        //                    .Add(attendance.CheckOutTime.Value.ToTimeSpan());

        //                if (checkOut < checkIn)
        //                    checkOut = checkOut.AddDays(1);

        //                var actualDuration = checkOut - checkIn;
        //                attendance.TotalHours = actualDuration;

        //                var employee = await _context.Employees
        //                    .FirstOrDefaultAsync(e =>
        //                        e.AtdEmpCode == attendance.AtdEmpCode &&
        //                        e.LocationID == attendance.LocationID);

        //                var empDeptPos = await _context.EmpDeptPositions
        //                    .FirstOrDefaultAsync(x => x.EmpID == employee.EmpID);

        //                attendance.StandardizedHours = await ApplyDailyRules(
        //                    attendance.LocationID,
        //                    empDeptPos?.EmpTypeID,
        //                    actualDuration
        //                );
        //            }

        //            else
        //            {
        //                attendance.TotalHours = null;
        //            }

        //            _context.Attendances.Add(attendance);
        //        }
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest($"An error occurred while processing the attendance records: {ex.Message}");
        //    }

        //    return Ok("Import Successfull");
        //}

        [HttpPost]
        public async Task<ActionResult> PostAttendance(List<Attendance> attendances)
        {
            try
            {
                foreach (var attendance in attendances)
                {
                    if (attendance == null)
                        return BadRequest("One or more attendance records are null.");

                    if (!attendance.Date.HasValue)
                        continue;

                    Task.Delay(100000).Wait();

                    //Console.WriteLine("Checkin" + attendance.CheckInTime.Value);
                    EMS.Services.FileLogger.LogMessage($"Checkin {attendance.CheckInTime.Value}");
                    //Console.WriteLine("Checkout" + attendance.CheckOutTime.Value);
                    EMS.Services.FileLogger.LogMessage($"Checkin {attendance.CheckInTime.Value}");
                    //Console.WriteLine("LocationID" + attendance.LocationID);
                    EMS.Services.FileLogger.LogMessage($"Checkin {attendance.CheckInTime.Value}");
                    Task.Delay(100000).Wait();
                    if (attendance.CheckInTime.HasValue && attendance.CheckOutTime.HasValue)
                    {
                        // ---- Time calculation (CORRECT) ----
                        var baseDate = attendance.Date.Value.Date;

                        var checkIn = baseDate.Add(
                            attendance.CheckInTime.Value.ToTimeSpan());

                        var checkOut = baseDate.Add(
                            attendance.CheckOutTime.Value.ToTimeSpan());

                        if (checkOut < checkIn)
                            checkOut = checkOut.AddDays(1);

                        var actualDuration = checkOut - checkIn;
                        attendance.TotalHours = actualDuration;

                        // ---- Fetch employee ----
                        var employee = await _context.Employees
                            .FirstOrDefaultAsync(e =>
                                e.AtdEmpCode == attendance.AtdEmpCode &&
                                e.LocationID == attendance.LocationID);

                        if (employee == null)
                            continue;

                        var empDeptPos = await _context.EmpDeptPositions
                            .FirstOrDefaultAsync(x => x.EmpID == employee.EmpID);
                        Task.Delay(100000).Wait();
                        //Console.WriteLine("===== EMP TYPE TRACE =====");
                        EMS.Services.FileLogger.LogMessage("===== EMP TYPE TRACE =====");
                        //Console.WriteLine($"Employee.EmpID        : {employee.EmpID}");
                        EMS.Services.FileLogger.LogMessage($"Employee.EmpID        : {employee.EmpID}");
                        //Console.WriteLine($"EmpDeptPos.EmpTypeID  : {empDeptPos?.EmpTypeID}");
                        EMS.Services.FileLogger.LogMessage($"EmpDeptPos.EmpTypeID  : {empDeptPos?.EmpTypeID}");
                        //Console.WriteLine($"Passing EmpType       : {empDeptPos?.EmpTypeID}");
                        EMS.Services.FileLogger.LogMessage($"Passing EmpType       : {empDeptPos?.EmpTypeID}");
                        //Console.WriteLine("==========================");
                        EMS.Services.FileLogger.LogMessage("==========================");
                        Task.Delay(100000).Wait();

                        attendance.StandardizedHours = await ApplyDailyRules(
                            attendance.LocationID,
                            empDeptPos?.EmpTypeID,
                            actualDuration
                        );
                    }

                    // ---- UPSERT attendance ----
                    var existing = await _context.Attendances.FirstOrDefaultAsync(a =>
                        a.AtdEmpCode == attendance.AtdEmpCode &&
                        a.Date == attendance.Date &&
                        a.LocationID == attendance.LocationID);

                    if (existing != null)
                    {
                        existing.CheckInTime = attendance.CheckInTime;
                        existing.CheckOutTime = attendance.CheckOutTime;
                        existing.TotalHours = attendance.TotalHours;
                        existing.StandardizedHours = attendance.StandardizedHours;
                    }
                    else
                    {
                        _context.Attendances.Add(attendance);
                    }
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok("Import Successful");
        }


        [HttpGet("GetEmpAttendancebyIDandMonth")]
        public async Task<ActionResult<object>> GetAttendanceforEmployeeMonth(int empID, int month)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpID == empID);
            if (emp == null)
            {
                return NotFound($"Employee with ID {empID} not found.");
            }
            var attendance = await _context.Attendances
                .Where(a => a.AtdEmpCode == emp.AtdEmpCode && a.Date.HasValue && a.Date.Value.Month == month)
                .ToListAsync();
            var totalhours = attendance.Sum(a => a.TotalHours?.TotalHours ?? 0);
            var longestlogin = attendance
                .Where(a => a.TotalHours.HasValue)
                .OrderByDescending(a => a.TotalHours.Value)
                .FirstOrDefault();
            return Ok(new { attendance, totalhours, longestlogin });
        }

        // DELETE: api/Attendances/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null)
            {
                return NotFound();
            }

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AttendanceExists(int id)
        {
            return _context.Attendances.Any(e => e.AttendaceID == id);
        }


        //[HttpPost("ImportAttendance/{locationID}")]
        //public IActionResult ImportAttendance(IFormFile file, int locationID)
        //{
        //    if (file == null || file.Length == 0)
        //        return BadRequest(new { Message = "No file uploaded or file is empty." });

        //    try
        //    {
        //        IWorkbook workbook;
        //        using (var stream = file.OpenReadStream())
        //        {
        //            var ext = Path.GetExtension(file.FileName);
        //            if (ext.Equals(".xls", StringComparison.OrdinalIgnoreCase))
        //                workbook = new HSSFWorkbook(stream);
        //            else
        //                workbook = new XSSFWorkbook(stream);
        //        }

        //        if (workbook.NumberOfSheets <= 0)
        //            return BadRequest(new { Message = "The workbook contains no worksheets." });

        //        var attendances = new List<Attendance>();

        //        // Loop through all sheets
        //        for (int sheetIndex = 0; sheetIndex < workbook.NumberOfSheets; sheetIndex++)
        //        {
        //            var sheet = workbook.GetSheetAt(sheetIndex);
        //            if (sheet == null) continue;

        //            int currentEmpId = 0; // Track currently active Emp ID

        //            // Loop through all rows in the sheet
        //            for (int rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
        //            {
        //                var row = sheet.GetRow(rowIndex);
        //                if (row == null) continue;

        //                // Check if this row contains an Emp Code in column 3 (index 2)
        //                var empCodeCell = row.GetCell(2);
        //                if (empCodeCell != null && int.TryParse(empCodeCell.ToString().Trim(), out int empIdCandidate))
        //                {
        //                    currentEmpId = empIdCandidate; // Found new employee code
        //                    continue; // Skip the row, attendance rows follow
        //                }

        //                // Skip until we have a valid employee ID
        //                if (currentEmpId == 0) continue;

        //                // Try to read date cell from column index 1
        //                var dateCell = row.GetCell(1);
        //                var dateValue = TryGetDate(dateCell);
        //                if (!dateValue.HasValue) continue; // skip rows without a valid date

        //                // Extract attendance times
        //                var checkIn = TryGetTime(row.GetCell(2)); // InTime
        //                var checkOut = TryGetTime(row.GetCell(3)); // OutTime

        //                var attendance = new Attendance
        //                {
        //                    LocationID = locationID,
        //                    AtdEmpCode = currentEmpId,
        //                    Date = dateValue.Value,
        //                    CheckInTime = checkIn,
        //                    CheckOutTime = checkOut
        //                };

        //                // Calculate total hours if both times are valid
        //                if (attendance.CheckInTime.HasValue && attendance.CheckOutTime.HasValue)
        //                {
        //                    var checkInTs = attendance.CheckInTime.Value.ToTimeSpan();
        //                    var checkOutTs = attendance.CheckOutTime.Value.ToTimeSpan();

        //                    // Night shift handling (crosses midnight)
        //                    if (checkOutTs < checkInTs)
        //                    {
        //                        checkOutTs = checkOutTs.Add(TimeSpan.FromDays(1));
        //                    }
        //                    var actualDuration = checkOutTs - checkInTs;
        //                    attendance.TotalHours = actualDuration;


        //                }


        //                attendances.Add(attendance);
        //            }
        //        }

        //        _context.Attendances.AddRange(attendances);
        //        _context.SaveChanges();

        //        return Ok(new { Message = "Import successful", Count = attendances.Count });
        //    }
        //    catch (ArgumentException ex) when (ex.Message.Contains("Sheet index"))
        //    {
        //        return BadRequest(new { Message = "The workbook has no accessible sheets or the first sheet is missing." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { Message = "Failed to import attendance.", Error = ex.Message });
        //    }
        //}

        //break new one

        //[HttpPost("ImportAttendance/{locationID}")]
        //public async Task<IActionResult> ImportAttendance(IFormFile file, int locationID)
        //{
        //    if (file == null || file.Length == 0)
        //        return BadRequest(new { Message = "No file uploaded or file is empty." });

        //    try
        //    {
        //        IWorkbook workbook;
        //        using (var stream = file.OpenReadStream())
        //        {
        //            var ext = Path.GetExtension(file.FileName);
        //            workbook = ext.Equals(".xls", StringComparison.OrdinalIgnoreCase)
        //                ? new HSSFWorkbook(stream)
        //                : new XSSFWorkbook(stream);
        //        }

        //        if (workbook.NumberOfSheets <= 0)
        //            return BadRequest(new { Message = "The workbook contains no worksheets." });

        //        var attendances = new List<Attendance>();

        //        for (int sheetIndex = 0; sheetIndex < workbook.NumberOfSheets; sheetIndex++)
        //        {
        //            var sheet = workbook.GetSheetAt(sheetIndex);
        //            if (sheet == null) continue;

        //            int currentEmpId = 0;

        //            for (int rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
        //            {
        //                var row = sheet.GetRow(rowIndex);
        //                if (row == null) continue;

        //                // Employee Code Row
        //                var empCodeCell = row.GetCell(2);
        //                if (empCodeCell != null &&
        //                    int.TryParse(empCodeCell.ToString().Trim(), out int empIdCandidate))
        //                {
        //                    currentEmpId = empIdCandidate;
        //                    continue;
        //                }

        //                if (currentEmpId == 0) continue;

        //                var dateValue = TryGetDate(row.GetCell(1));
        //                if (!dateValue.HasValue) continue;

        //                var checkIn = TryGetTime(row.GetCell(2));
        //                var checkOut = TryGetTime(row.GetCell(3));

        //                var attendance = new Attendance
        //                {
        //                    LocationID = locationID,
        //                    AtdEmpCode = currentEmpId,
        //                    Date = dateValue.Value,
        //                    CheckInTime = checkIn,
        //                    CheckOutTime = checkOut
        //                };


        //                // ================= SAME LOGIC AS PostAttendance =================
        //                if (attendance.CheckInTime.HasValue && attendance.CheckOutTime.HasValue)
        //                {
        //                    // ---- Time calculation (CORRECT) ----
        //                    var baseDate = attendance.Date.Value.Date;

        //                    var checkIn1 = baseDate.Add(
        //                        attendance.CheckInTime.Value.ToTimeSpan());

        //                    var checkOut1 = baseDate.Add(
        //                        attendance.CheckOutTime.Value.ToTimeSpan());

        //                    if (checkOut < checkIn)
        //                        checkOut1 = checkOut1.AddDays(1);

        //                    var actualDuration = checkOut - checkIn;
        //                    attendance.TotalHours = actualDuration;

        //                    // ---- Fetch employee ----
        //                    var employee = await _context.Employees
        //                        .FirstOrDefaultAsync(e =>
        //                            e.AtdEmpCode == attendance.AtdEmpCode &&
        //                            e.LocationID == attendance.LocationID);

        //                    if (employee == null)
        //                        continue;

        //                    var empDeptPos = await _context.EmpDeptPositions
        //                        .FirstOrDefaultAsync(x => x.EmpID == employee.EmpID);

        //                    attendance.StandardizedHours = await ApplyDailyRules(
        //                        attendance.LocationID,
        //                        empDeptPos?.EmpTypeID,
        //                        actualDuration
        //                    );
        //                }
        //                else
        //                {
        //                    attendance.TotalHours = null;
        //                    attendance.StandardizedHours = null;
        //                }
        //                // ================================================================

        //                attendances.Add(attendance);
        //            }
        //        }

        //        _context.Attendances.AddRange(attendances);
        //        await _context.SaveChangesAsync();

        //        return Ok(new { Message = "Import successful", Count = attendances.Count });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            Message = "Failed to import attendance.",
        //            Error = ex.Message
        //        });
        //    }
        //}


        [HttpPost("ImportAttendance/{locationID}")]
        public async Task<IActionResult> ImportAttendance(IFormFile file, int locationID)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { Message = "No file uploaded or file is empty." });

            try
            {
                IWorkbook workbook;
                using (var stream = file.OpenReadStream())
                {
                    var ext = Path.GetExtension(file.FileName);
                    workbook = ext.Equals(".xls", StringComparison.OrdinalIgnoreCase)
                        ? new HSSFWorkbook(stream)
                        : new XSSFWorkbook(stream);
                }

                if (workbook.NumberOfSheets <= 0)
                    return BadRequest(new { Message = "The workbook contains no worksheets." });

                var attendances = new List<Attendance>();
                var empCodes = new HashSet<int>();

                // =======================
                // 1️⃣ READ EXCEL
                // =======================
                for (int sheetIndex = 0; sheetIndex < workbook.NumberOfSheets; sheetIndex++)
                {
                    var sheet = workbook.GetSheetAt(sheetIndex);
                    if (sheet == null) continue;

                    int currentEmpCode = 0;

                    for (int rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
                    {
                        var row = sheet.GetRow(rowIndex);
                        if (row == null) continue;

                        // Employee Code row
                        var empCodeCell = row.GetCell(2);
                        if (empCodeCell != null &&
                            int.TryParse(empCodeCell.ToString().Trim(), out int empCode))
                        {
                            currentEmpCode = empCode;
                            empCodes.Add(currentEmpCode);
                            continue;
                        }

                        if (currentEmpCode == 0) continue;

                        var dateValue = TryGetDate(row.GetCell(1));
                        if (!dateValue.HasValue) continue;

                        var checkIn = TryGetTime(row.GetCell(2));
                        var checkOut = TryGetTime(row.GetCell(3));

                        attendances.Add(new Attendance
                        {
                            LocationID = locationID,
                            AtdEmpCode = currentEmpCode,
                            Date = dateValue.Value,
                            CheckInTime = checkIn,
                            CheckOutTime = checkOut
                        });
                    }
                }

                if (!attendances.Any())
                    return Ok(new { Message = "No attendance records found." });

                // =======================
                // 2️⃣ FETCH EMPLOYEES ONCE
                // =======================
                var employees = await _context.Employees
                    .Where(e =>
                        e.AtdEmpCode.HasValue &&
                        empCodes.Contains(e.AtdEmpCode.Value) &&
                        e.LocationID == locationID)
                    .ToListAsync();

                var employeeByCode = employees
                    .ToDictionary(e => e.AtdEmpCode.Value);

                // =======================
                // 3️⃣ FETCH EMP DEPT POS ONCE
                // =======================
                var empIds = employees.Select(e => e.EmpID).ToList();

                var empDeptPositions = await _context.EmpDeptPositions
                    .Where(e => empIds.Contains(e.EmpID))
                    .ToListAsync();

                var empDeptPosByEmpId = empDeptPositions
                    .ToDictionary(e => e.EmpID);

                // =======================
                // 4️⃣ PROCESS ATTENDANCE
                // =======================
                foreach (var attendance in attendances)
                {
                    if (!attendance.Date.HasValue ||
                        !attendance.CheckInTime.HasValue ||
                        !attendance.CheckOutTime.HasValue)
                    {
                        attendance.TotalHours = null;
                        attendance.StandardizedHours = null;
                        continue;
                    }

                    if (!employeeByCode.TryGetValue(attendance.AtdEmpCode.Value, out var employee))
                        continue;

                    if (!empDeptPosByEmpId.TryGetValue(employee.EmpID, out var empDeptPos))
                        continue;

                    // ---- Time calculation ----
                    var baseDate = attendance.Date.Value.Date;

                    var checkInDateTime = baseDate.Add(attendance.CheckInTime.Value.ToTimeSpan());
                    var checkOutDateTime = baseDate.Add(attendance.CheckOutTime.Value.ToTimeSpan());

                    if (checkOutDateTime < checkInDateTime)
                        checkOutDateTime = checkOutDateTime.AddDays(1);

                    var actualDuration = checkOutDateTime - checkInDateTime;

                    attendance.TotalHours = actualDuration;

                    // ---- Apply Daily Rules ----
                    attendance.StandardizedHours = await ApplyDailyRules(
                        attendance.LocationID,
                        empDeptPos.EmpTypeID,
                        actualDuration
                    );
                }

                // =======================
                // 5️⃣ SAVE TO DB
                // =======================
                _context.Attendances.AddRange(attendances);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Message = "Import successful",
                    Count = attendances.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Failed to import attendance.",
                    Error = ex.Message
                });
            }
        }


        /*[HttpGet("GetEmployeesWithAttendance/{year:int}/{month:int}")]
        public async Task<IActionResult> GetEmployeesWithAttendance(int year, int month)
        {
            var attendances = await (
                from a in _context.Attendances
                join e in _context.Employees
                    on a.AtdEmpCode equals e.AtdEmpCode // both should be same type (int? or int)
                where a.Date.HasValue &&
                      a.Date.Value.Year == year &&
                      a.Date.Value.Month == month
                select new
                {
                    a.AttendaceID,   // ⚠ check your DB field spelling
                    a.AtdEmpCode,
                    e.FirstName,
                    e.LastName,
                    a.Date,
                    a.CheckInTime,
                    a.CheckOutTime,
                    a.TotalHours,
                    a.LocationID
                }
            ).ToListAsync().ConfigureAwait(false);

            if (!attendances.Any())
            {
                return NotFound(new { Message = $"No attendance records found for {month}/{year}." });
            }

            var result = attendances
                .GroupBy(a => new { a.AtdEmpCode, a.FirstName, a.LastName, a.LocationID })
                .Select(g =>
                {
                    // Sum ticks safely
                    long totalTicks = g.Sum(x => x.TotalHours?.Ticks ?? 0);
                    var totalTime = new TimeSpan(totalTicks);

                    return new
                    {
                        g.Key.AtdEmpCode,
                        g.Key.FirstName,
                        g.Key.LastName,
                        g.Key.LocationID,
                        AttendanceRecords = g.Select(x => new
                        {
                            x.AttendaceID,
                            x.Date,
                            x.CheckInTime,
                            x.CheckOutTime,
                            x.TotalHours
                        }).ToList(),
                        // Format as HHH:MM:SS (not capped at 24h)
                        TotalHoursWorked = $"{(int)totalTime.TotalHours}:{totalTime.Minutes:D2}:{totalTime.Seconds:D2}"
                    };
                })
                .OrderBy(g => g.AtdEmpCode)
                .ThenBy(g => g.LocationID)
                .ToList();

            return Ok(result);
        }*/

        /*[HttpGet("GetEmployeesWithAttendance/{year:int}/{month:int}")]
        public async Task<IActionResult> GetEmployeesWithAttendance(int year, int month)
        {
            var attendances = await (
                from a in _context.Attendances
                join e in _context.Employees
                    on a.AtdEmpCode equals e.AtdEmpCode
                where a.Date.HasValue &&
                      a.Date.Value.Year == year &&
                      a.Date.Value.Month == month
                select new
                {
                    a.AttendaceID,
                    a.AtdEmpCode,
                    e.FirstName,
                    e.LastName,
                    a.Date,
                    a.CheckInTime,
                    a.CheckOutTime,
                    a.TotalHours,
                    EmployeeLocationID = e.LocationID // ✅ use employee location
                }
            ).ToListAsync().ConfigureAwait(false);

            if (!attendances.Any())
            {
                return NotFound(new { Message = $"No attendance records found for {month}/{year}." });
            }

            var result = attendances
                .GroupBy(a => new { a.AtdEmpCode, a.EmployeeLocationID }) // ✅ group by employee location
                .Select(g =>
                {
                    long totalTicks = g.Sum(x => x.TotalHours?.Ticks ?? 0);
                    var totalTime = new TimeSpan(totalTicks);

                    return new
                    {
                        g.Key.AtdEmpCode,
                        g.Key.EmployeeLocationID, // ✅ employee location
                        FirstName = g.First().FirstName,
                        LastName = g.First().LastName,
                        AttendanceRecords = g.Select(x => new
                        {
                            x.AttendaceID,
                            x.Date,
                            x.CheckInTime,
                            x.CheckOutTime,
                            x.TotalHours
                        }).ToList(),
                        TotalHoursWorked = $"{(int)totalTime.TotalHours}:{totalTime.Minutes:D2}:{totalTime.Seconds:D2}"
                    };
                })
                .OrderBy(g => g.AtdEmpCode)
                .ThenBy(g => g.EmployeeLocationID)
                .ToList();

            return Ok(result);
        }*/


        [HttpGet("GetEmployeesWithAttendance/{year:int}/{month:int}")]
        public async Task<IActionResult> GetEmployeesWithAttendance(int year, int month)
        {
            var attendances = await (
                from a in _context.Attendances
                join e in _context.Employees
                    on new { a.AtdEmpCode, a.LocationID } // 👈 join using both fields
                    equals new { e.AtdEmpCode, e.LocationID }
                where a.Date.HasValue &&
                      a.Date.Value.Year == year &&
                      a.Date.Value.Month == month
                select new
                {
                    a.AttendaceID,
                    a.AtdEmpCode,
                    e.FirstName,
                    e.LastName,
                    a.Date,
                    a.CheckInTime,
                    a.CheckOutTime,
                    a.TotalHours,
                    EmployeeLocationID = e.LocationID // ✅ employee location
                }
            ).ToListAsync().ConfigureAwait(false);

            if (!attendances.Any())
            {
                return NotFound(new { Message = $"No attendance records found for {month}/{year}." });
            }

            var result = attendances
                .GroupBy(a => new { a.AtdEmpCode, a.EmployeeLocationID }) // ✅ grouped correctly
                .Select(g =>
                {
                    long totalTicks = g.Sum(x => x.TotalHours?.Ticks ?? 0);
                    var totalTime = new TimeSpan(totalTicks);

                    return new
                    {
                        g.Key.AtdEmpCode,
                        g.Key.EmployeeLocationID,
                        FirstName = g.First().FirstName,
                        LastName = g.First().LastName,
                        AttendanceRecords = g.Select(x => new
                        {
                            x.AttendaceID,
                            x.Date,
                            x.CheckInTime,
                            x.CheckOutTime,
                            x.TotalHours
                        }).ToList(),
                        TotalHoursWorked = $"{(int)totalTime.TotalHours}:{totalTime.Minutes:D2}:{totalTime.Seconds:D2}"
                    };
                })
                .OrderBy(g => g.AtdEmpCode)
                .ThenBy(g => g.EmployeeLocationID)
                .ToList();

            return Ok(result);
        }

        //[HttpPost("LeaveRegularization")]
        //public async Task<ActionResult> LeaveRegularization()
        //{
        //    var employees = await _context.Employees.ToListAsync();

        //    foreach (var emp in employees)
        //    {
        //        // Get approved Paid/Sick leaves
        //        var leaves = await _context.Leaves
        //            .Where(l => l.EmpID == emp.EmpID && l.IsApproved == true
        //                        && (l.LeaveType == "On-Duty"))
        //            .ToListAsync();

        //        foreach (var leave in leaves)
        //        {
        //            DateTime startDate;
        //            DateTime endDate;

        //            if (leave.StartDate == null && leave.EndDate != null)
        //            {
        //                // Single-day leave (use EndDate)
        //                startDate = leave.EndDate.Value.Date;
        //                endDate = leave.EndDate.Value.Date;
        //            }
        //            else if (leave.StartDate != null && leave.EndDate != null)
        //            {
        //                // Multi-day leave (range between StartDate and EndDate)
        //                startDate = leave.StartDate.Value.Date;
        //                endDate = leave.EndDate.Value.Date;
        //            }
        //            else
        //            {
        //                // Invalid case, skip
        //                continue;
        //            }

        //            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
        //            {
        //                // Check if attendance already exists for this employee/date
        //                var existingAttendance = await _context.Attendances
        //                    .FirstOrDefaultAsync(a => a.AtdEmpCode == emp.EmpID && a.Date == date);

        //                if (existingAttendance == null)
        //                {
        //                    if (leave.LeaveType == "On-Duty")
        //                    {
        //                        int onDutyHours = leave.OnDutyHours ?? 0;

        //                        // Cap checkout time to 23:59 if >= 24
        //                        TimeOnly checkOutTime;
        //                        if (onDutyHours >= 24)
        //                        {
        //                            checkOutTime = new TimeOnly(23, 59);
        //                        }
        //                        else
        //                        {
        //                            checkOutTime = new TimeOnly(onDutyHours, 0);
        //                        }

        //                        var attendance = new Attendance
        //                        {
        //                            AtdEmpCode = emp.EmpID,
        //                            Date = date,
        //                            CheckInTime = new TimeOnly(0, 0),
        //                            CheckOutTime = checkOutTime,
        //                            TotalHours = TimeSpan.FromHours(onDutyHours),
        //                            StandardizedHours = TimeSpan.FromHours(onDutyHours)
        //                        };

        //                        _context.Attendances.Add(attendance);
        //                    }
        //                    else
        //                    {
        //                        var attendance = new Attendance
        //                        {
        //                            AtdEmpCode = emp.EmpID,
        //                            Date = date,
        //                            CheckInTime = new TimeOnly(10, 0),
        //                            CheckOutTime = new TimeOnly(18, 0),
        //                            TotalHours = TimeSpan.FromHours(8)
        //                        };
        //                        _context.Attendances.Add(attendance);
        //                    }
        //                    // Insert new leave attendance


        //                }
        //                else
        //                {
        //                    // Update existing to mark as leave
        //                    existingAttendance.CheckInTime = new TimeOnly(10, 0);
        //                    existingAttendance.CheckOutTime = new TimeOnly(18, 0);
        //                    existingAttendance.TotalHours = TimeSpan.FromHours(8);
        //                    _context.Attendances.Update(existingAttendance);
        //                }
        //            }
        //        }
        //    }

        //    await _context.SaveChangesAsync();
        //    return Ok("Leave regularization completed successfully.");
        //}

        [HttpPost("LeaveRegularization")]
        public async Task<ActionResult> LeaveRegularization()
        {
            var employees = await _context.Employees.ToListAsync();

            EMS.Services.FileLogger.Log("===== Leave Regularization Started =====");

            foreach (var emp in employees)
            {
                var leaves = await _context.Leaves
                    .Where(l => l.EmpID == emp.EmpID
                                && l.IsApproved == true
                                && l.LeaveType == "On-Duty")
                    .ToListAsync();

                foreach (var leave in leaves)
                {
                    DateTime startDate;
                    DateTime endDate;

                    if (leave.StartDate == null && leave.EndDate != null)
                    {
                        startDate = leave.EndDate.Value.Date;
                        endDate = leave.EndDate.Value.Date;
                    }
                    else if (leave.StartDate != null && leave.EndDate != null)
                    {
                        startDate = leave.StartDate.Value.Date;
                        endDate = leave.EndDate.Value.Date;
                    }
                    else
                    {
                        EMS.Services.FileLogger.Log($"Skipped invalid leave | LeaveID: {leave.LeaveID}");
                        continue;
                    }

                    int totalDays = (endDate - startDate).Days + 1;
                    int totalOnDutyHours = leave.OnDutyHours ?? 0;

                    if (totalDays <= 0 || totalOnDutyHours <= 0)
                    {
                        EMS.Services.FileLogger.Log($"Skipped leave with invalid hours | LeaveID: {leave.LeaveID}");
                        continue;
                    }

                    double hoursPerDay = (double)totalOnDutyHours / totalDays;

                    for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                    {
                        var existingAttendance = await _context.Attendances
                            .FirstOrDefaultAsync(a =>
                                a.AtdEmpCode == emp.AtdEmpCode &&
                                a.LocationID == emp.LocationID &&
                                a.Date == date);

                        double dailyHours = Math.Min(hoursPerDay, 24);

                        TimeOnly checkOutTime =
                            dailyHours >= 24
                                ? new TimeOnly(23, 59)
                                : TimeOnly.FromTimeSpan(TimeSpan.FromHours(dailyHours));

                        if (existingAttendance == null)
                        {
                            var attendance = new Attendance
                            {
                                AtdEmpCode = emp.AtdEmpCode,
                                LocationID = emp.LocationID,
                                Date = date,
                                CheckInTime = new TimeOnly(0, 0),
                                CheckOutTime = checkOutTime,
                                TotalHours = TimeSpan.FromHours(dailyHours),
                                StandardizedHours = TimeSpan.FromHours(dailyHours)
                            };

                            _context.Attendances.Add(attendance);

                            EMS.Services.FileLogger.Log(
                                $"CREATED | EmpID:{emp.EmpID} | Date:{date:yyyy-MM-dd} | Hours:{dailyHours}"
                            );
                        }
                        else
                        {
                            existingAttendance.CheckInTime = new TimeOnly(0, 0);
                            existingAttendance.CheckOutTime = checkOutTime;
                            existingAttendance.TotalHours = TimeSpan.FromHours(dailyHours);
                            existingAttendance.StandardizedHours = TimeSpan.FromHours(dailyHours);

                            _context.Attendances.Update(existingAttendance);

                            EMS.Services.FileLogger.Log(
                                $"UPDATED | EmpID:{emp.EmpID} | Date:{date:yyyy-MM-dd} | Hours:{dailyHours}"
                            );
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();

            EMS.Services.FileLogger.Log("===== Leave Regularization Completed =====");

            return Ok("Leave regularization completed successfully.");
        }


        [HttpPost("StoreTotalAttendanceHours")]
        public async Task<IActionResult> StoreTotalAttendanceHours(int Year, int Month)
        {
            // Get all employees
            var employees = await _context.Employees.ToListAsync();

            foreach (var emp in employees)
            {
                // Fetch attendance records for this employee in the given year and month
                var attendanceRecords = await _context.Attendances
                    .Where(a => a.AtdEmpCode == emp.AtdEmpCode &&
                                a.Date.HasValue &&
                                a.Date.Value.Year == Year &&
                                a.Date.Value.Month == Month
                                && a.LocationID == emp.LocationID)
                    .ToListAsync();

                if (attendanceRecords.Count > 0)
                {
                    // Sum up total hours for the employee
                    var sumActual = (decimal)attendanceRecords
        .Where(a => a.TotalHours.HasValue)
        .Sum(a => a.TotalHours.Value.TotalHours);

                    // 2. Sum daily standardized hours
                    var sumDailyStandardized = (decimal)attendanceRecords
                        .Where(a => a.StandardizedHours.HasValue)
                        .Sum(a => a.StandardizedHours.Value.TotalHours);

                    var finalPayrollHours = await ApplyMonthlyRounding(sumDailyStandardized);

                    // Create a new AttendanceTotalHours entry
                    var totalRecord = new AttendanceTotalHours
                    {
                        EmpID = emp.EmpID,
                        Year = Year,
                        Month = Month,
                        ActualTotalHours = sumActual,
                        StandardizedTotalHours = finalPayrollHours
                    };

                    // Check if record already exists -> Update, else Insert
                    var existingRecord = await _context.AttendanceTotalHours
                        .FirstOrDefaultAsync(x => x.EmpID == emp.EmpID && x.Year == Year && x.Month == Month);

                    if (existingRecord != null)
                    {
                        existingRecord.ActualTotalHours = totalRecord.ActualTotalHours;
                        existingRecord.StandardizedTotalHours = totalRecord.StandardizedTotalHours;
                        _context.AttendanceTotalHours.Update(existingRecord);
                    }
                    else
                    {
                        await _context.AttendanceTotalHours.AddAsync(totalRecord);
                    }
                }
            }




            await _context.SaveChangesAsync();

            return Ok("Total attendance hours stored successfully.");
        }

        [HttpPost("ImportTotalHours")]
        public async Task<IActionResult> ImportTotalHours(List<AttendanceTotalHours> totalHoursList)
        {
            if (totalHoursList == null || totalHoursList.Count == 0)
            {
                return BadRequest("No data provided for import.");
            }

            foreach (var totalHours in totalHoursList)
            {
                if (totalHours == null)
                {
                    return BadRequest("One or more records are null.");
                }

                // Check if record already exists -> Update, else Insert
                var existingRecord = await _context.AttendanceTotalHours
                    .FirstOrDefaultAsync(x => x.EmpID == totalHours.EmpID && x.Year == totalHours.Year && x.Month == totalHours.Month);

                if (existingRecord != null)
                {
                    existingRecord.ActualTotalHours = totalHours.ActualTotalHours;
                    existingRecord.StandardizedTotalHours = totalHours.StandardizedTotalHours;
                    _context.AttendanceTotalHours.Update(existingRecord);
                }
                else
                {
                    await _context.AttendanceTotalHours.AddAsync(totalHours);
                }
            }

            await _context.SaveChangesAsync();

            return Ok("Import successful.");
        }

        /*[HttpGet("GetHoursbyEmployees")]
        public async Task<IActionResult> GetTotalHoursByEmployees(int Year, int Month)
        {
            var totalHoursList = await _context.AttendanceTotalHours
                .Where(ath => ath.Year == Year && ath.Month == Month)
                .Join(_context.Employees,
                      ath => ath.EmpID,
                      emp => emp.EmpID,
                      (ath, emp) => new
                      {
                          ath.AthID,
                          emp.EmpID,
                          emp.FirstName,
                          emp.LastName,
                          ath.Year,
                          ath.Month,
                          ath.TotalHours
                      })
                .ToListAsync();

            if (totalHoursList.Count == 0)
            {
                return NotFound("No records found for the specified month and year.");
            }

            return Ok(totalHoursList);
        }*/

        [HttpGet("GetHoursbyEmployees")]
        public async Task<IActionResult> GetTotalHoursByEmployees(int Year, int Month)
        {
            var totalHoursList = await _context.AttendanceTotalHours
                .Where(ath => ath.Year == Year && ath.Month == Month)
                .GroupJoin(
                    _context.Employees,
                    ath => ath.EmpID,
                    emp => emp.EmpID,
                    (ath, empGroup) => new { ath, empGroup }
                )
                .SelectMany(
                    x => x.empGroup.DefaultIfEmpty(), // Left join
                    (x, emp) => new
                    {
                        x.ath.AthID,
                        EmpID = x.ath.EmpID,
                        FirstName = emp != null ? emp.FirstName : null,
                        LastName = emp != null ? emp.LastName : null,
                        x.ath.Year,
                        x.ath.Month,
                        x.ath.StandardizedTotalHours
                    }
                )
                .ToListAsync();

            if (totalHoursList.Count == 0)
            {
                return NotFound("No records found for the specified month and year.");
            }

            return Ok(totalHoursList);
        }


        [HttpPut("UpdateAttendanceTotalHours")]
        public async Task<IActionResult> UpdateAttendanceHours(UpdateRequest updaterequest)
        {
            var record = await _context.AttendanceTotalHours.FirstOrDefaultAsync(x => x.EmpID == updaterequest.EmpID && x.Year == updaterequest.Year && x.Month == updaterequest.Month);
            if (record == null)
            {
                return NotFound("Record not found.");
            }
            record.StandardizedTotalHours = updaterequest.NewTotalHours;
            _context.AttendanceTotalHours.Update(record);
            await _context.SaveChangesAsync();
            return Ok("Total hours updated successfully.");
        }

        // Helper method for date extraction
        private DateTime? TryGetDate(ICell cell)
        {
            if (cell == null) return null;
            if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
                return cell.DateCellValue;
            if (DateTime.TryParse(cell.ToString(), out DateTime parsedDate))
                return parsedDate;
            return null;
        }

        // Helper method for time extraction
        private TimeOnly? TryGetTime(ICell cell)
        {
            if (cell == null) return null;

            if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
            {
                var dateTimeValue = cell.DateCellValue; // This is DateTime?
                if (dateTimeValue.HasValue)
                    return TimeOnly.FromDateTime(dateTimeValue.Value);
                else
                    return null;
            }

            if (DateTime.TryParse(cell.ToString(), out DateTime parsed))
                return TimeOnly.FromDateTime(parsed);

            return null;
        }

        private async Task<TimeSpan?> ApplyDailyRules(
    int? locationId,
    int? empType,
    TimeSpan? actualDuration)
        {
            //Task.Delay(100).Wait();
            //Console.WriteLine($"Applying daily rules for LocationID: {locationId}, EmpType: {empType}, ActualDuration: {actualDuration}");
            if (actualDuration == null || locationId == null)
                return actualDuration;

            var rule = await _context.AttendanceDailyRules
                .Where(r =>
                    r.LocationID == locationId &&
                    (r.EmpType == null || r.EmpType == empType) &&
                    actualDuration >= r.MinHours &&
                    (r.MaxHours == null || actualDuration < r.MaxHours))
                .OrderByDescending(r => r.MinHours)
                .FirstOrDefaultAsync();
            //Task.Delay(100).Wait();
            //Console.WriteLine($"Matched Rule: {rule?.RuleID}, RewardedHours: {rule?.RewardedHours}");

            return rule?.RewardedHours ?? actualDuration;
        }


        //    private async Task<TimeSpan?> ApplyDailyRules(
        //int? locationId,
        //int? empType,
        //TimeSpan? actualDuration)
        //    {
        //        if (actualDuration == null || locationId == null)
        //            return actualDuration;

        //        decimal actualHours = (decimal)actualDuration.Value.TotalHours;

        //        var rule = await _context.AttendanceDailyRules
        //            .Where(r =>
        //                r.LocationID == locationId &&
        //                (r.EmpType == null || r.EmpType == empType) &&
        //                actualHours >= r.MinHours &&
        //                (r.MaxHours == null || actualHours <= r.MaxHours))
        //            .OrderByDescending(r => r.EmpType.HasValue)
        //            .ThenByDescending(r => r.MinHours)
        //            .FirstOrDefaultAsync();

        //        return rule != null
        //            ? TimeSpan.FromHours((double)rule.RewardedHours)
        //            : actualDuration;
        //    }


        private async Task<decimal> ApplyMonthlyRounding(decimal totalHours)
        {
            var rule = await _context.AttendanceMonthlyRules
                .Where(r => totalHours >= r.ThresholdMin && totalHours <= r.ThresholdMax)
                .OrderByDescending(r => r.ThresholdMin) // Prioritize more specific/higher thresholds
                .FirstOrDefaultAsync();

            return rule != null ? rule.TargetHours : totalHours;
        }

        public class UpdateRequest
        {
            public int EmpID { get; set; }
            public int Year { get; set; }
            public int Month { get; set; }
            public decimal NewTotalHours { get; set; }
        }

    }
}
