using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kolte_Tech_Test.Models;
using Kolte_Tech_Test.Data;

namespace Kolte_Tech_Test.Controllers
{
    public class EmployeeDetailsController : Controller
    {
        // GET: EmployeeDetails
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult SaveEmpDetails(VMSaveEmployeeDetails model)
        {
            string Message = "";
            try
            {
                using (var db = new Kolte_Tech_MachineTestEntities()) 
                {                 
                    var employee = db.Employees.FirstOrDefault(e => e.EmployeeId == model.EmployeeId);
                    if (employee == null)
                    {                      
                        employee = new Employee
                        {
                            EmployeeName = model.Name,
                            EmployeeCity = model.City,
                            Email = model.Email,
                            DateOfBirth = DateTime.Parse(model.DateofBrith),
                            ContactNo = model.ContactNo
                        };
                        db.Employees.Add(employee);
                        db.SaveChanges();
                        int newEmployeeId = employee.EmployeeId;
                        if (model.EmpExperience != null && model.EmpExperience.Count > 0)
                        {
                            foreach (var exp in model.EmpExperience)
                            {
                                var experience = new Experience
                                {
                                    EmployeeId = newEmployeeId,  
                                    CompanyName = exp.CompanyName,
                                    StartDate = DateTime.Parse(exp.StartDate),
                                    EndDate = DateTime.Parse(exp.EndDate),
                                    YearOfExperience = exp.YearofExperince
                                };
                                db.Experiences.Add(experience);
                            }

                            db.SaveChanges();
                        }
                        Message = "Added Successfully";                      
                    }
                    else
                    {                        
                        employee.EmployeeName = model.Name;
                        employee.EmployeeCity = model.City;
                        employee.Email = model.Email;
                        employee.DateOfBirth = DateTime.Parse(model.DateofBrith);
                        employee.ContactNo = model.ContactNo;
                        var incomingExpIds = model.EmpExperience.Select(x => x.ExperienceId).ToList();
                        var toDelete = employee.Experiences
                                        .Where(x => !incomingExpIds.Contains(x.ExperienceId)).ToList();

                        foreach (var del in toDelete)
                            db.Experiences.Remove(del);
                        foreach (var exp in model.EmpExperience)
                        {
                            if (exp.ExperienceId > 0)
                            {
                                var existing = employee.Experiences
                                                .FirstOrDefault(x => x.ExperienceId == exp.ExperienceId);
                                if (existing != null)
                                {
                                    existing.CompanyName = exp.CompanyName;
                                    existing.StartDate = DateTime.Parse(exp.StartDate);
                                    existing.EndDate = DateTime.Parse(exp.EndDate);
                                    existing.YearOfExperience = exp.YearofExperince;
                                }
                            }
                            else
                            {
                                var newExp = new Experience
                                {
                                    CompanyName = exp.CompanyName,
                                    StartDate = DateTime.Parse(exp.StartDate),
                                    EndDate = DateTime.Parse(exp.EndDate),
                                    YearOfExperience = exp.YearofExperince
                                };
                                employee.Experiences.Add(newExp);
                            }
                        }

                        db.SaveChanges();
                        Message = "Updated Successfully";
                    }
                }
                return Json(Message, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                Message = "Something is Worng Try Again";
                return Json(Message, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetEmpData()
        {
            try
            {
                Kolte_Tech_MachineTestEntities db = new Kolte_Tech_MachineTestEntities();
                List<VMEmployee> lstempdata = new List<VMEmployee>();
                var empdata = db.Employees.ToList();
                if (empdata != null)
                {
                    foreach (var emp in empdata)
                    {
                        lstempdata.Add(new VMEmployee()
                        {
                            Name = emp.EmployeeName,
                            City = emp.EmployeeCity,
                            ContactNo = emp.ContactNo,
                            Email = emp.Email,
                            DateofBrith = emp.DateOfBirth.ToString("dd-MM-yyyy"),
                            EmployeeId = emp.EmployeeId

                        });
                    }
                }
                return Json(lstempdata, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw;

            }
        }
        public ActionResult GetEmployeeById(int empId)
        {
            try
            {
                Kolte_Tech_MachineTestEntities db = new Kolte_Tech_MachineTestEntities();
                var emp = db.Employees.FirstOrDefault(e => e.EmployeeId == empId);
                var experiences = db.Experiences.Where(ex => ex.EmployeeId == emp.EmployeeId).ToList();
                List<VMExperience> empexplst = new List<VMExperience>();
                if (experiences != null)
                {
                    foreach (var ex in experiences)
                    {
                        empexplst.Add(new VMExperience()
                        {
                            CompanyName = ex.CompanyName,
                            StartDate = ex.StartDate.ToString("yyyy-MM-dd"),
                            EndDate = ex.EndDate.Value.ToString("yyyy-MM-dd"),
                            YearofExperince = ex.YearOfExperience,
                            EmployeeId = ex.EmployeeId,
                            ExperienceId = ex.ExperienceId
                        });
                    }
                }
                VMSaveEmployeeDetails vmEmp = new VMSaveEmployeeDetails()
                {
                    EmployeeId = emp.EmployeeId,
                    Name = emp.EmployeeName,
                    City = emp.EmployeeCity,
                    Email = emp.Email,
                    DateofBrith = emp.DateOfBirth.ToString("yyyy-MM-dd"),
                    ContactNo = emp.ContactNo,
                    EmpExperience = empexplst
                };
                return Json(vmEmp, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public ActionResult DeleteEmployee(int empId)
        {
            try
            {
                using (Kolte_Tech_MachineTestEntities db = new Kolte_Tech_MachineTestEntities())
                {
                    var emp = db.Employees.FirstOrDefault(e => e.EmployeeId == empId);
                    var expList = db.Experiences.Where(x => x.EmployeeId == empId).ToList();
                    if (expList.Any())
                    {
                        db.Experiences.RemoveRange(expList);
                    }
                    db.Employees.Remove(emp);
                    db.SaveChanges();
                    return Json("Employee deleted successfully", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("some thing wrong Please try again", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetReport()
        {
            try
            {
                Kolte_Tech_MachineTestEntities db = new Kolte_Tech_MachineTestEntities();

                var rawReport = (from emp in db.Employees
                                 join ex in db.Experiences
                                 on emp.EmployeeId equals ex.EmployeeId
                                 select new
                                 {
                                     emp.EmployeeId,
                                     emp.EmployeeName,
                                     emp.EmployeeCity,
                                     emp.Email,
                                     emp.ContactNo,
                                     emp.DateOfBirth,
                                     ex.CompanyName,
                                     ex.StartDate,
                                     ex.EndDate,
                                     ex.YearOfExperience
                                 })
                 .OrderBy(e => e.EmployeeId)
                 .ToList();                
                var report = rawReport.Select(r => new
                {
                    r.EmployeeId,
                    r.EmployeeName,
                    r.EmployeeCity,
                    r.Email,
                    r.ContactNo,
                    dob = r.DateOfBirth.ToString("dd-MM-yyyy") ,
                    startDate = r.StartDate.ToString("dd-MM-yyyy") ,
                    endDate = r.EndDate.HasValue ? r.EndDate.Value.ToString("dd-MM-yyyy") : "",
                    r.CompanyName,
                    r.YearOfExperience
                }).ToList();

                return Json(report, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                throw;
            }

        }
    }
}