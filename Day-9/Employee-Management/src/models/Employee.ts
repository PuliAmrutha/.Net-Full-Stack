import { LogClasss } from "../decorators/LogClass.js";
import { Required } from "../decorators/Required.js";
@LogClasss
 export class Employee1{
  @Required
  empName: string;
  empID: number;
  empAddress: string;
  empstatus: boolean;
  constructor(
    empName: string,
    empID: number,
    empAddress: string,
    empstatus: boolean,
  ) {
    this.empName = empName;
    this.empID = empID;
    this.empAddress = empAddress;
    this.empstatus = empstatus;
  }
  GetEmpDetails(){
    console.log(`${this.empName} i am working in Hcl Tech as intern and my Id is ${this.empID}`);
    console.log(`${this.empAddress} My addresssss`);
  }
}
