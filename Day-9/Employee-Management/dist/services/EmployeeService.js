export class EmployeeService {
    constructor() {
        this.employeees = [];
        this.managers = [];
    }
    addEmployee(emp) {
        this.employeees.push(emp);
        console.log("Employee added Succcess");
    }
    displayEmployees() {
        this.employeees.forEach((element) => {
            element.GetEmpDetails();
        });
    }
    addManager(manager) {
        this.managers.push(manager);
        console.log("Manager added successfully!");
    }
    // Display Managers
    displayManagers() {
        this.managers.forEach((manager) => {
            manager.GetEmpDetails();
            manager.getManagerDetails();
        });
    }
}
//# sourceMappingURL=EmployeeService.js.map