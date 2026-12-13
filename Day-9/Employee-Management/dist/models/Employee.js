var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
import { LogClasss } from "../decorators/LogClass.js";
import { Required } from "../decorators/Required.js";
let Employee1 = class Employee1 {
    constructor(empName, empID, empAddress, empstatus) {
        this.empName = empName;
        this.empID = empID;
        this.empAddress = empAddress;
        this.empstatus = empstatus;
    }
    GetEmpDetails() {
        console.log(`${this.empName} i am working in Hcl Tech as intern and my Id is ${this.empID}`);
        console.log(`${this.empAddress} My addresssss`);
    }
};
__decorate([
    Required
], Employee1.prototype, "empName", void 0);
Employee1 = __decorate([
    LogClasss
], Employee1);
export { Employee1 };
//# sourceMappingURL=Employee.js.map