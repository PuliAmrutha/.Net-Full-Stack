import { Employee1 } from "../models/Employee.js";
import { Manager1 } from "../models/Manager.js";
export class EmployeeService {
  private employeees: Employee1[] = [];
  private managers: Manager1[] = [];
  addEmployee(emp: Employee1): void {
    this.employeees.push(emp);
    console.log("Employee added Succcess");
  }
  displayEmployees(): void {
    this.employeees.forEach((element) => {
      element.GetEmpDetails();
    });
  }
  addManager(manager: Manager1): void {
    this.managers.push(manager);
    console.log("Manager added successfully!");
  }

  // Display Managers
  displayManagers(): void {
    this.managers.forEach((manager) => {
      manager.GetEmpDetails();
      manager.getManagerDetails();
    });
  }
}
