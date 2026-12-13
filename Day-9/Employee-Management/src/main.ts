
import { Employee1 } from "./models/Employee.js";
import { Manager1 } from "./models/Manager.js";
import { Department } from "./models/Department.js";
import { EmployeeService } from "./services/EmployeeService.js";

// Create Employee Service
const service = new EmployeeService();

console.log("----------------- EMPLOYEE MANAGEMENT SYSTEM --------------");

// Create Employees
const emp1 = new Employee1(
    "Amrutha",
    101,
    "Ongole",
    true
);

const emp2 = new Employee1(
    "Priya",
    102,
    "Hyderabad",
    true
);

// Add Employees
service.addEmployee(emp1);
service.addEmployee(emp2);

// Display Employees
service.displayEmployees();
const manager1 = new Manager1(
    "Senior Manager",
    10,
    "Amrutha",
    201,
    "Ongole",
    true
);

// Add Manager
service.addManager(manager1);

// Display Managers
service.displayManagers();

// Create Department

const dept1 = new Department(
    301,
    "IT",
    "Hyderabad",
    25,
    500000
);

dept1.getDepartmentDetails();
console.log("Total Employees:", dept1.getEmployeeCount());
dept1.updateDepartment("Bangalore");
