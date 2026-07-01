using Microsoft.AspNetCore.Mvc;
using RepositoryUsingEFCoreInMVC.GenericRepository;
using RepositoryUsingEFCoreInMVC.Models;
using RepositoryUsingEFCoreInMVC.Repository;

namespace RepositoryUsingEFCoreInMVC.Controllers;

public class EmployeeController : Controller
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IGenericRepository<Employee, int> _genericEmployeeRepository;

    public EmployeeController(
        IEmployeeRepository employeeRepository ,
        IGenericRepository<Employee, int> genericRepository
        )
    {
        _employeeRepository = employeeRepository;
        _genericEmployeeRepository = genericRepository;
    }

    [HttpGet]
    public async Task<ActionResult> Index()
    {
        //Call the GetAll Method of the EmployeeRepository instance
        var model = await _employeeRepository.GetAllAsync();

        //you cannot access the GetEmployeesByDepartment and GetEmployeesByGender methods using generic repository
        //var model = repository.GetEmployeesByDepartment("IT");
        // var model = await _employeeRepository.GetEmployeesByGenderAsync("Male");

        return View(model);
    }

    //The following Action Method will open the Add Employee view
    [HttpGet]
    public ActionResult AddEmployee()
    {
        return View();
    }

    //The following Action Method will be called when you click on the Submit button on the Add Employee view
    [HttpPost]
    public async Task<ActionResult> AddEmployee(Employee model)
    {
        //First Check whether the Model State is Valid or not
        if (ModelState.IsValid)
        {
            //If Model State is Valid, then call the Insert method GenericRepository to make the Entity State Added
            await _genericEmployeeRepository.AddAsync(model);

            //To make the changes permanent in the database, call the Save method of GenericRepository
            await _genericEmployeeRepository.SaveAsync();

            //Once the data is saved into the database, redirect to the Index View
            return RedirectToAction("Index", "Employee");
        }

        //If the Model state is not valid, then stay on the current AddEmployee view
        return View();
    }

    //The following Action Method will open the Edit Employee view based on the EmployeeId
    [HttpGet]
    public async Task<ActionResult> EditEmployee(int EmployeeId)
    {
        //First, Fetch the Employee information by calling the GetById method of GenericRepository
        Employee? model = await _genericEmployeeRepository.GetByIdAsync(EmployeeId);

        if (model is null)
        {
            return NotFound("Employee not found");
        }

        //Then Pass the Employee data to the Edit view
        return View(model);
    }

    //The following Action Method will be called when you click on the Submit button on the Edit Employee view
    [HttpPost]
    public async Task<ActionResult> EditEmployee(Employee model)
    {
        //First Check whether the Model State is Valid or not
        if (ModelState.IsValid)
        {
            //If Valid, then call the Update Method of GenericRepository to make the Entity State Modified
            _genericEmployeeRepository.Update(model);

            //To make the changes permanent in the database, call the Save method of GenericRepository
            await _genericEmployeeRepository.SaveAsync();

            //Once the updated data is saved into the database, redirect to the Index View
            return RedirectToAction("Index", "Employee");
        }
        else
        {
            //If the Model State is invalid, then stay on the same view
            return View(model);
        }
    }

    //The following Action Method will open the Delete Employee view based on the EmployeeId
    [HttpGet]
    public async Task<ActionResult> DeleteEmployee(int EmployeeId)
    {
        //First, Fetch the Employee information by calling the GetById method of GenericRepository
        Employee? model = await _genericEmployeeRepository.GetByIdAsync(EmployeeId);

        // Pattern matching prevents NullReferenceExceptions
        if (model is null)
        {
            return NotFound("Employee not found");
        }

        //Then Pass the Employee data to the Delete view
        return View(model);
    }

    //The following Action Method will be called when you click on the Submit button on the Delete Employee view
    [HttpPost]
    public async Task<ActionResult> Delete(int employeeID)
    {
        Employee? employee = await _genericEmployeeRepository.GetByIdAsync(employeeID);

        if (employee is null)
        {
            return NotFound("Employee not found");
        } 

        //Call the Delete Method of the GenericRepository to Make the Entity State Deleted 
        _genericEmployeeRepository.Delete(employee);
        
        //Then Call the Save Method to delete the entity from the database permanently
        await _genericEmployeeRepository.SaveAsync();

        //And finally, redirect the user to the Index View
        return RedirectToAction("Index", "Employee");
    }
}