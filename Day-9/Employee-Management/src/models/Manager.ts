import { LogMethod } from "../decorators/LogMethod.js";
import { Employee1 } from "./Employee.js";
export class Manager1 extends Employee1 {
  managerLevel: string;
  teamSize: number;
  constructor(
    managerLevel: string,
    teamSize: number,
    empName: string,
    empID: number,
    empAddress: string,
    empstatus: boolean
  ) {
    super(empName, empID, empAddress, empstatus);
    this.managerLevel = managerLevel;
    this.teamSize = teamSize;
  }
  @LogMethod
  getManagerDetails(): void {
    console.log(`${this.managerLevel} and ${this.teamSize}`);
  }
}
