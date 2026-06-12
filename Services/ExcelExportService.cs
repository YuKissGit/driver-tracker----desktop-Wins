using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public static class ExcelExportService
    {
        public static void ExportTrips(string filePath, List<Trip> trips, string dateDescription)
        {
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Delivery Records");

                // Page Title
                ws.Cell("A1").Value = $"Food Factory Driver Delivery Report ({dateDescription})";
                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.Size = 16;
                ws.Cell("A1").Style.Font.FontColor = XLColor.FromHtml("#0F172A");
                ws.Range("A1:G1").Merge();

                // Column Headers
                string[] headers = {
                    "Date",
                    "Driver Name",
                    "Customer Name",
                    "Delivery Address",
                    "Stop Time (mins)",
                    "Distance (km)",
                    "Driving Time"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = ws.Cell(3, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E293B");
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    cell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#CBD5E1");
                }

                int currentRow = 4;
                double grandTotalDistance = 0;
                double grandTotalDrivingTime = 0;
                double grandTotalStopTime = 0;

                foreach (var trip in trips)
                {
                    // For each delivery point in order
                    for (int i = 0; i < trip.DeliveryPoints.Count; i++)
                    {
                        var pt = trip.DeliveryPoints[i];
                        ws.Cell(currentRow, 1).Value = trip.Date.ToString("yyyy-MM-dd");
                        ws.Cell(currentRow, 2).Value = trip.DriverName;
                        ws.Cell(currentRow, 3).Value = pt.CustomerName;
                        ws.Cell(currentRow, 4).Value = pt.Address;
                        ws.Cell(currentRow, 5).Value = pt.StopTimeMinutes;

                        // Distance and time for the segment ending at this customer
                        double segmentDist = 0;
                        double segmentTime = 0;
                        if (trip.RouteSegments != null && i < trip.RouteSegments.Count)
                        {
                            segmentDist = trip.RouteSegments[i].DistanceKm;
                            segmentTime = trip.RouteSegments[i].DurationMinutes;
                        }

                        ws.Cell(currentRow, 6).Value = segmentDist;
                        ws.Cell(currentRow, 7).Value = FormatDuration(segmentTime);

                        grandTotalDistance += segmentDist;
                        grandTotalDrivingTime += segmentTime;
                        grandTotalStopTime += pt.StopTimeMinutes;

                        // Apply borders
                        for (int col = 1; col <= 7; col++)
                        {
                            var c = ws.Cell(currentRow, col);
                            c.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            c.Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                            if (col == 1 || col == 2 || col == 5 || col == 6 || col == 7)
                            {
                                c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            }
                        }

                        currentRow++;
                    }

                    // Add return segment (C -> Company)
                    if (trip.RouteSegments != null && trip.RouteSegments.Count > trip.DeliveryPoints.Count)
                    {
                        var returnSegment = trip.RouteSegments.Last();
                        ws.Cell(currentRow, 1).Value = trip.Date.ToString("yyyy-MM-dd");
                        ws.Cell(currentRow, 2).Value = trip.DriverName;
                        ws.Cell(currentRow, 3).Value = "Return to Company";
                        ws.Cell(currentRow, 4).Value = trip.CompanyAddress;
                        ws.Cell(currentRow, 5).Value = 0;
                        ws.Cell(currentRow, 6).Value = returnSegment.DistanceKm;
                        ws.Cell(currentRow, 7).Value = FormatDuration(returnSegment.DurationMinutes);

                        grandTotalDistance += returnSegment.DistanceKm;
                        grandTotalDrivingTime += returnSegment.DurationMinutes;

                        // Apply borders
                        for (int col = 1; col <= 7; col++)
                        {
                            var c = ws.Cell(currentRow, col);
                            c.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            c.Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                            c.Style.Font.Italic = true;
                            c.Style.Font.FontColor = XLColor.FromHtml("#64748B");
                            if (col == 1 || col == 2 || col == 5 || col == 6 || col == 7)
                            {
                                c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            }
                        }

                        currentRow++;
                    }
                }

                // Empty separation row
                currentRow++;

                // Summary Section Block
                int startSummaryRow = currentRow;
                ws.Cell(currentRow, 1).Value = "Summary Info";
                ws.Cell(currentRow, 1).Style.Font.Bold = true;
                ws.Cell(currentRow, 1).Style.Font.Size = 12;
                ws.Cell(currentRow, 1).Style.Font.FontColor = XLColor.White;
                ws.Cell(currentRow, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#475569");
                ws.Range(currentRow, 1, currentRow, 2).Merge();

                // 1. Total Mileage
                currentRow++;
                ws.Cell(currentRow, 1).Value = "Total Distance";
                ws.Cell(currentRow, 2).Value = $"{Math.Round(grandTotalDistance, 2)} km";

                // 2. Total Driving Time
                currentRow++;
                ws.Cell(currentRow, 1).Value = "Total Driving Time";
                ws.Cell(currentRow, 2).Value = FormatDuration(grandTotalDrivingTime);

                // 3. Total Stop Time
                currentRow++;
                ws.Cell(currentRow, 1).Value = "Total Stop Time";
                ws.Cell(currentRow, 2).Value = $"{grandTotalStopTime} mins";

                // 4. Total Work Time
                currentRow++;
                ws.Cell(currentRow, 1).Value = "Total Work Time";
                double grandTotalWorkTime = grandTotalDrivingTime + grandTotalStopTime;
                ws.Cell(currentRow, 2).Value = FormatDuration(grandTotalWorkTime);

                // 5. Average Speed
                currentRow++;
                ws.Cell(currentRow, 1).Value = "Average Speed";
                double avgSpeed = grandTotalDrivingTime > 0 ? (grandTotalDistance / (grandTotalDrivingTime / 60.0)) : 0;
                ws.Cell(currentRow, 2).Value = $"{Math.Round(avgSpeed, 2)} km/h";

                // Styling Summary Cells
                for (int r = startSummaryRow; r <= currentRow; r++)
                {
                    for (int c = 1; c <= 2; c++)
                    {
                        var cell = ws.Cell(r, c);
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        cell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#94A3B8");
                        if (r > startSummaryRow)
                        {
                            cell.Style.Font.Bold = true;
                            if (c == 1)
                            {
                                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F1F5F9");
                                cell.Style.Font.FontColor = XLColor.FromHtml("#334155");
                            }
                            else
                            {
                                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                                cell.Style.Font.FontColor = XLColor.FromHtml("#0F172A");
                            }
                        }
                    }
                }

                // Auto fit columns to contents
                ws.Columns().AdjustToContents();
                
                // Save workbook to disk
                workbook.SaveAs(filePath);
            }
        }

        private static string FormatDuration(double minutes)
        {
            int hrs = (int)(minutes / 60);
            int mins = (int)Math.Round(minutes % 60);
            
            // Handle rounding overflow (e.g. 59.7 -> 60)
            if (mins >= 60)
            {
                hrs += 1;
                mins -= 60;
            }

            if (hrs > 0)
            {
                return $"{hrs} hrs {mins} mins";
            }
            return $"{mins} mins";
        }
    }
}
