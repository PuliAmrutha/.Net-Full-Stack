export class Department {
    constructor(departmentId, departmentName, location, employeeCount, departmentBudget) {
        this.departmentId = departmentId;
        this.departmentName = departmentName;
        this.location = location;
        this.employeeCount = employeeCount;
        this.departmentBudget = departmentBudget;
    }
    getDepartmentDetails() {
        console.log(`${this.departmentName},${this.departmentId}, an dtotal budget ${this.departmentBudget}`);
        console.log(`${this.location}`);
    }
    updateDepartment(DeptLocation) {
        this.location = DeptLocation;
        console.log(this.location);
    }
    getEmployeeCount() {
        return this.employeeCount;
    }
}
//# sourceMappingURL=Department.js.map