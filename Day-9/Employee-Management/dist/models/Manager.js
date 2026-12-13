var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
import { LogMethod } from "../decorators/LogMethod.js";
import { Employee1 } from "./Employee.js";
export class Manager1 extends Employee1 {
    constructor(managerLevel, teamSize, empName, empID, empAddress, empstatus) {
        super(empName, empID, empAddress, empstatus);
        this.managerLevel = managerLevel;
        this.teamSize = teamSize;
    }
    getManagerDetails() {
        console.log(`${this.managerLevel} and ${this.teamSize}`);
    }
}
__decorate([
    LogMethod
], Manager1.prototype, "getManagerDetails", null);
//# sourceMappingURL=Manager.js.map