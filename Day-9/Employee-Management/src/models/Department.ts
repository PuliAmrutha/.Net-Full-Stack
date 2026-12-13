 export class Department{
    departmentId:number;
    departmentName:string;
    location:string;
    employeeCount:number;
    departmentBudget:number;
    constructor(    departmentId:number,
    departmentName:string,
    location:string,
    employeeCount:number,
    departmentBudget:number){
        this.departmentId=departmentId;
        this.departmentName=departmentName;
        this.location=location;
        this.employeeCount=employeeCount;
        this.departmentBudget=departmentBudget;
    }
    getDepartmentDetails():void{
        console.log(`${this.departmentName},${this.departmentId}, an dtotal budget ${this.departmentBudget}`);
        console.log(`${this.location}`);
    }
    updateDepartment(DeptLocation:string){
        this.location=DeptLocation
        console.log(this.location);
    }
    getEmployeeCount():number{
        return this.employeeCount
    }
}